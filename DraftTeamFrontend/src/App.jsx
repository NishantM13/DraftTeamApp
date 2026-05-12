import {
  Route,
  createBrowserRouter,
  createRoutesFromElements,
  RouterProvider,
} from "react-router-dom";

import AuthLayout from "./layouts/AuthLayout";
import MainLayout from "./layouts/MainLayout";
import Login from "./pages/Login";
import Register from "./pages/Register";
import Dashboard from "./pages/Dashboard";
import LeagueLayout from "./layouts/LeagueLayout";
import ScoresPage from "./pages/ScoresPage";
import ManageLeaguePage from "./pages/ManageLeaguePage";
import AthletesPage from "./pages/AthletesPage"
import LeagueHome from "./pages/LeagueHome";
import Navbar from "./components/Navbar";
import AboutPage from "./pages/AboutPage";
import ProfilePage from "./pages/ProfilePage";
import NotFoundPage from "./pages/NotFoundPage";

const App = () => {
  const router = createBrowserRouter(
    createRoutesFromElements(
      <>
      <Route element={<AuthLayout />}>
        <Route path="/" element={<Login />} />
        <Route path="/login" element={<Login />} />
        <Route path="/register" element={<Register />} />
      </Route>

      <Route element={<MainLayout />}>
        <Route path="/dashboard" element={<Dashboard />} />
        <Route path="/profile" element={<ProfilePage />} />
        <Route path="/about" element={<AboutPage />} />

        <Route path="/league/:leagueId" element={<LeagueLayout />}>
          <Route index element={<LeagueHome />} />
          <Route path="scores" element={<ScoresPage />} />
          <Route path="athletes" element={<AthletesPage />} />
          <Route path="manage" element={<ManageLeaguePage />} />
        </Route>
      </Route>

      <Route path="*" element={<NotFoundPage />} />
    </>
    )
  );

  return <RouterProvider router={router} />;
};

export default App;
