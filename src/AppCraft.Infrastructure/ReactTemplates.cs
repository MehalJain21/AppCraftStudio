using System.Text.Json;
using AppCraft.Application.Code;
using Scriban;

namespace AppCraft.Infrastructure.Data;

internal static class ReactTemplates
{
    public static List<CodeFile> Files(List<TableDesign> tables)
    {
        var names = tables.Select(t => Capital(t.Name)).ToList();

        var files = new List<CodeFile>
        {
            new("client/package.json", Package),
            new("client/index.html", Html),
            new("client/vite.config.ts", Vite),
            new("client/tsconfig.json", TsConfig),
            new("client/src/main.tsx", Main),
            new("client/src/index.css", Css),
            new("client/src/App.tsx", Template.Parse(App).Render(new { Tables = names }))
        };

                foreach (var table in tables)
        {
            var name = Capital(table.Name);
            var fields = table.Fields.Select(ToView).ToList();
            var parents = (table.Parents ?? []).Select(p => new
            {
                Name = Capital(p),
                Key = JsonNamingPolicy.CamelCase.ConvertName(Capital(p) + "Id")
            }).ToList();

            var code = Template.Parse(Page).Render(new { Name = name, Fields = fields, Parents = parents });

            files.Add(new($"client/src/pages/{name}Page.tsx", code));
        }

        return files;
    }

    // decides the input box, saved value and shown text for one field
    private static object ToView(FieldDesign field)
    {
        var label = Capital(field.Name);
        var key = JsonNamingPolicy.CamelCase.ConvertName(label);
        var required = field.IsRequired ? " required" : "";
        var max = field.MaxLength is null ? "" : $" maxLength={{{field.MaxLength}}}";

        var input = field.Type switch
        {
            "Number" => $"<input name=\"{key}\" type=\"number\" placeholder=\"{label}\"{required} />",
            "Decimal" => $"<input name=\"{key}\" type=\"number\" step=\"any\" placeholder=\"{label}\"{required} />",
            "YesNo" => $"<label><input name=\"{key}\" type=\"checkbox\" /> {label}</label>",
            "Date" => $"<label>{label} <input name=\"{key}\" type=\"date\"{required} /></label>",
            _ => $"<input name=\"{key}\" placeholder=\"{label}\"{required}{max} />"
        };

        var value = field.Type switch
        {
            "Number" or "Decimal" => $"data.get('{key}') ? Number(data.get('{key}')) : null",
            "YesNo" => $"data.get('{key}') === 'on'",
            _ => $"data.get('{key}') || null"
        };

        var show = field.Type switch
        {
            "YesNo" => "{row." + key + " ? 'Yes' : 'No'}",
            "Date" => "{String(row." + key + " ?? '').slice(0, 10)}",
            _ => "{String(row." + key + " ?? '')}"
        };

        return new { Label = label, Key = key, Input = input, Value = value, Show = show };
    }

    private static string Capital(string text) => char.ToUpper(text[0]) + text[1..];

    private const string Package = """
        {
          "name": "generated-client",
          "private": true,
          "type": "module",
          "scripts": { "dev": "vite" },
          "dependencies": { "react": "latest", "react-dom": "latest" },
          "devDependencies": {
            "@types/react": "latest",
            "@types/react-dom": "latest",
            "@vitejs/plugin-react": "latest",
            "vite": "latest"
          }
        }
        """;

    private const string Html = """
        <!doctype html>
        <html lang="en">
          <head>
            <meta charset="UTF-8" />
            <meta name="viewport" content="width=device-width, initial-scale=1.0" />
            <title>My app</title>
          </head>
          <body>
            <div id="root"></div>
            <script type="module" src="/src/main.tsx"></script>
          </body>
        </html>
        """;

    private const string Vite = """
        import { defineConfig } from 'vite'
        import react from '@vitejs/plugin-react'

        export default defineConfig({
          plugins: [react()],
          server: { port: 5174, proxy: { '/api': 'http://localhost:5200' } },
        })
        """;

    private const string TsConfig = """
        {
          "compilerOptions": {
            "target": "ES2022",
            "module": "ESNext",
            "moduleResolution": "bundler",
            "jsx": "react-jsx",
            "strict": true,
            "noEmit": true,
            "types": ["vite/client"]
          },
          "include": ["src"]
        }
        """;

    private const string Main = """
        import { createRoot } from 'react-dom/client'
        import App from './App'
        import './index.css'

        createRoot(document.getElementById('root')!).render(<App />)
        """;

    private const string Css = """
        body { margin: 0; font-family: sans-serif; background: #fff8f1; color: #4a1420; }
        main { max-width: 900px; margin: 0 auto; padding: 24px; }
        nav, form { display: flex; flex-wrap: wrap; gap: 10px; margin-bottom: 20px; }
        input { padding: 10px; border: 1px solid #e5b8c0; border-radius: 8px; }
        button { padding: 10px 18px; color: white; background: #c8243c; border: 0; border-radius: 999px; cursor: pointer; }
        table { width: 100%; border-collapse: collapse; background: white; }
        th, td { padding: 10px; text-align: left; border-bottom: 1px solid #f9c9d4; }
        """;

    private const string App = """
        import { useState } from 'react'
        {{~ for t in tables ~}}
        import {{ t }}Page from './pages/{{ t }}Page'
        {{~ end ~}}

        const pages = [
        {{~ for t in tables ~}}
          { name: '{{ t }}', Page: {{ t }}Page },
        {{~ end ~}}
        ]

        export default function App() {
          const [selected, setSelected] = useState(0)
          const { Page } = pages[selected]

          return (
            <main>
              <nav>
                {pages.map((p, i) => (
                  <button key={p.name} onClick={() => setSelected(i)}>{p.name}</button>
                ))}
              </nav>
              <Page />
            </main>
          )
        }
        """;

      private const string Page = """
        import { useEffect, useState } from 'react'
        import type { SyntheticEvent } from 'react'

        type Row = Record<string, unknown> & { id: string }

        // shows the first text value of a row, not its id
        function nameOf(item: Row) {
          const text = Object.entries(item).find(
            ([key, value]) => key !== 'id' && !key.endsWith('Id') && typeof value === 'string')
          return String(text?.[1] ?? item.id)
        }

        function nameOfId(list: Row[] | undefined, id: unknown) {
          const item = list?.find((i) => i.id === id)
          return item ? nameOf(item) : ''
        }

        export default function {{ name }}Page() {
          const [rows, setRows] = useState<Row[]>([])
          const [lists, setLists] = useState<Record<string, Row[]>>({})
          const [version, setVersion] = useState(0)
          const [error, setError] = useState('')

          useEffect(() => {
            fetch('/api/{{ name }}')
              .then((response) => {
                if (!response.ok) throw new Error()
                return response.json()
              })
              .then(setRows)
              .catch(() => setError('Could not load. Is the API running?'))
          }, [version])

          useEffect(() => {
        {{~ for p in parents ~}}
            fetch('/api/{{ p.name }}')
              .then((response) => (response.ok ? response.json() : []))
              .then((items) => setLists((old) => ({ ...old, {{ p.key }}: items })))
              .catch(() => setError('Could not load {{ p.name }}.'))
        {{~ end ~}}
          }, [])

          async function add(event: SyntheticEvent<HTMLFormElement>) {
            event.preventDefault()
            setError('')
            const form = event.currentTarget
            const data = new FormData(form)

            const response = await fetch('/api/{{ name }}', {
              method: 'POST',
              headers: { 'Content-Type': 'application/json' },
              body: JSON.stringify({
        {{~ for f in fields ~}}
                {{ f.key }}: {{ f.value }},
        {{~ end ~}}
        {{~ for p in parents ~}}
                {{ p.key }}: data.get('{{ p.key }}') || null,
        {{~ end ~}}
              }),
            })

            if (!response.ok) {
              const body = await response.json().catch(() => null)
              return setError(body?.error ?? 'Could not save.')
            }
            form.reset()
            setVersion((v) => v + 1)
          }

          async function remove(id: string) {
            if (!window.confirm('Delete this row?')) return
            const response = await fetch(`/api/{{ name }}/${id}`, { method: 'DELETE' })
            if (!response.ok) return setError('Could not delete.')
            setVersion((v) => v + 1)
          }

          return (
            <>
              <h1>{{ name }}</h1>
              {error && <p>{error}</p>}

              <form onSubmit={add}>
        {{~ for f in fields ~}}
                {{ f.input }}
        {{~ end ~}}
        {{~ for p in parents ~}}
                <select name="{{ p.key }}">
                  <option value="">Choose {{ p.name }}</option>
                  {(lists.{{ p.key }} ?? []).map((item) => (
                    <option key={item.id} value={item.id}>{nameOf(item)}</option>
                  ))}
                </select>
        {{~ end ~}}
                <button>Add</button>
              </form>

              <table>
                <thead>
                  <tr>
        {{~ for f in fields ~}}
                    <th>{{ f.label }}</th>
        {{~ end ~}}
        {{~ for p in parents ~}}
                    <th>{{ p.name }}</th>
        {{~ end ~}}
                    <th></th>
                  </tr>
                </thead>
                <tbody>
                  {rows.map((row) => (
                    <tr key={row.id}>
        {{~ for f in fields ~}}
                      <td>{{ f.show }}</td>
        {{~ end ~}}
        {{~ for p in parents ~}}
                      <td>{nameOfId(lists.{{ p.key }}, row.{{ p.key }})}</td>
        {{~ end ~}}
                      <td><button onClick={() => remove(row.id)}>Delete</button></td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </>
          )
        }
        """;
}