import { BrowserRouter, Navigate, Route, Routes } from 'react-router'
import AuthPage from './pages/AuthPage'
import Home from './pages/Home'
import Teams from './pages/Teams'
import Landing from './pages/Landing'
import Designer from './pages/Designer'
import CodeView from './pages/CodeView'
import PageBuilder from './pages/PageBuilder'
import PagePreview from './pages/PagePreview'
import Tests from './pages/Tests'
import Publish from './pages/Publish'
import Rehearsal from './pages/Rehearsal'
import Rebuild from './pages/Rebuild'
import Dashboard from './pages/Dashboard'

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<Landing />} />
        <Route path="/login" element={<AuthPage key="login" mode="login" />} />
        <Route path="/register" element={<AuthPage key="register" mode="register" />} />
        <Route path="/home" element={<Home />} />
        <Route path="/teams" element={<Teams />} />
        <Route path="/projects/:projectId/design" element={<Designer />} />
        <Route path="/projects/:projectId/code" element={<CodeView />} />
        <Route path="*" element={<Navigate to="/" replace />} />
        <Route path="/projects/:projectId/pages" element={<PageBuilder />} />
        <Route path="/projects/:projectId/preview" element={<PagePreview />} />
        <Route path="/projects/:projectId/tests" element={<Tests />} />
        <Route path="/projects/:projectId/publish" element={<Publish />} />
        <Route path="/app/:projectId" element={<PagePreview key="published" published />} />
        <Route path="/projects/:projectId/rehearsal" element={<Rehearsal />} />
        <Route path="/projects/:projectId/rebuild" element={<Rebuild />} />
        <Route path="/projects/:projectId/dashboard" element={<Dashboard />} />
      </Routes>
    </BrowserRouter>
  )
}