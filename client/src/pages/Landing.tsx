import { Link } from 'react-router'
import './Landing.css'

const features = [
  { title: 'Design your data', text: 'Make tables, fields and links without writing SQL.' },
  { title: 'Build pages', text: 'Drag and drop forms, tables, buttons and charts.' },
  { title: 'Get real code', text: 'C# APIs and React pages you can view and download.' },
  { title: 'Test and publish', text: 'One-click tests, then share your app with a link.' },
]

const steps = ['Design', 'Generate', 'Test', 'Publish']

export default function Landing() {
  const loggedIn = Boolean(localStorage.getItem('token'))

  return (
    <div className="landing">
      <header className="topbar">
        <div className="logo">AppCraft Studio</div>
        <nav className="topbar-right">
          {loggedIn ? (
            <Link className="btn" to="/home">Open studio</Link>
          ) : (
            <>
              <Link to="/login">Log in</Link>
              <Link className="btn" to="/register">Sign up</Link>
            </>
          )}
        </nav>
      </header>
      <div className="scallop" />

      <section className="hero">
        <h1>Bake your own app, no code needed</h1>
        <p>Design it, test it and publish it, all in one sweet little studio.</p>
        <Link className="btn big" to={loggedIn ? '/home' : '/register'}>
          Start creating
        </Link>
      </section>

      <div className="stripes" />

      <main className="container">
        <h2>What you can do</h2>
        <div className="grid">
          {features.map((feature) => (
            <article className="project" key={feature.title}>
              <h3>{feature.title}</h3>
              <p>{feature.text}</p>
              <span className="badge">Coming soon</span>
            </article>
          ))}
        </div>

        <h2>How it works</h2>
        <ol className="steps">
          {steps.map((step) => (
            <li key={step}>{step}</li>
          ))}
        </ol>

        <article className="new-project rehearsal">
          <span className="badge">Coming soon</span>
          <h2>Rebuild Rehearsal</h2>
          <p>
            Before a new version goes live, we replay old user actions on it with fake data.
            You see what will break, why, and how to fix it.
          </p>
        </article>
      </main>

      <div className="stripes" />
      <footer>Made by Mehal Jain</footer>
    </div>
  )
}