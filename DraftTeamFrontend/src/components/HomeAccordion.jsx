import { useState, useEffect } from "react";
import { useSelector } from "react-redux";
import api from "../services/api";
import LeagueCard from "./LeagueCard";

function HomeAccordion({ title, type }) {
  const [open, setOpen] = useState(false);
  const [leagues, setLeagues] = useState([]);
  const [searchTerm, setSearchTerm] = useState("");
  const userId = useSelector((state) => state.user.id);

  useEffect(() => {
    const fetchLeagues = async () => {
      try {
        let url = "";
        if (type === "organized") {
          url = `/UserLeague/organized/${userId}`;
        } else if (type === "playing") {
          url = `/UserLeague/joined/${userId}`;
        } else if (type === "join") {
          url = `/League/discover/${userId}`;
        }

        if (url) {
          const res = await api.get(url);
          setLeagues(res.data.leagues || []);
        }
      } catch (err) {
        console.error("Error fetching leagues:", err);
      }
    };

    if (open) {
      fetchLeagues();
    }
  }, [open, type, userId]);

  const handleSearch = async () => {
    try {
      let url = `/League/discover/${userId}`;
      if (searchTerm.trim() !== "") {
        url += `?code=${searchTerm}`;
      }
      const res = await api.get(url);
      setLeagues(res.data.leagues || []);
    } catch (err) {
      console.error("Error searching leagues:", err);
    }
  };

  const handleClear = () => {
    setSearchTerm("");
  };

  return (
    <div style={{ border: "1px solid #ccc", marginBottom: "10px" }}>
      <div
        onClick={() => setOpen(!open)}
        style={{
          cursor: "pointer",
          padding: "15px",
          backgroundColor: "#f5f5f5",
          fontWeight: "bold",
        }}
      >
        {title}
      </div>

      {open && (
        <div style={{ padding: "15px" }}>
          {type === "join" && (
            <div style={{ marginBottom: "10px", display: "flex", gap: "8px" }}>
              <input
                type="text"
                placeholder="Search leagues by code..."
                value={searchTerm}
                onChange={(e) => setSearchTerm(e.target.value)}
                style={{
                  flex: 1,
                  padding: "8px",
                  border: "1px solid #ccc",
                  borderRadius: "4px",
                }}
              />
              <button onClick={handleSearch}>Search</button>
              <button onClick={handleClear}>Clear</button>
            </div>
          )}

          {leagues.length === 0 ? (
            <p>No leagues found.</p>
          ) : (
            leagues.map((league) => (
              <LeagueCard key={league.leagueId} league={league} />
            ))
          )}
        </div>
      )}
    </div>
  );
}

export default HomeAccordion;
