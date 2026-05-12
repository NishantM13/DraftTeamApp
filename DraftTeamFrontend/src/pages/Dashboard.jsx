import { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { useDispatch } from "react-redux";
import { setUserId } from "../store/userSlice"; 
import api from "../services/api";
import HomeAccordion from "../components/HomeAccordion";
import CreateLeagueButton from "../components/CreateLeagueButton";

function Dashboard() {
  const [username, setUsername] = useState("");
  const navigate = useNavigate();
  const dispatch = useDispatch();

  useEffect(() => {
    const token = localStorage.getItem("token");

    if (!token) {
      navigate("/login");
      return;
    }

    const fetchDashboard = async () => {
      try {
        const res = await api.get("/dashboard");

        setUsername(res.data.username);
        dispatch(setUserId(res.data.userId));

      } catch (err) {
        if (err.response && err.response.status === 401) {
          localStorage.removeItem("token");
          navigate("/login");
        }
      }
    };

    fetchDashboard();
  }, [navigate, dispatch]);

  return (
    <div style={{ padding: "20px" }}>
      <h2 style={{ marginBottom: "20px" }}>
        Welcome to Draft Team {username}
      </h2>

      <div style={{ marginBottom: "20px" }}>
        <CreateLeagueButton />
      </div>

      <div style={{ display: "flex", flexDirection: "column", gap: "20px" }}>
        <HomeAccordion title="Manage" type="organized" />
        <HomeAccordion title="Playing" type="playing" />
        <HomeAccordion title="Discover" type="join" />
      </div>
    </div>
  );
}

export default Dashboard;
