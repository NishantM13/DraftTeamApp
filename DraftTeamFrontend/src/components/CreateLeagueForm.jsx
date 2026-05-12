import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { useSelector } from "react-redux";
import api from "../services/api";

function CreateLeagueForm({ onSuccess }) {
  const [name, setName] = useState("");
  const navigate = useNavigate();
  const userId = useSelector((state) => state.user.id);

  const handleSubmit = async (e) => {
    e.preventDefault();

    const payload = { organizerId: userId, name };

    try {
      const res = await api.post("/League/create", payload);
      const data = res.data;

      setName("");
      if (onSuccess) onSuccess();

      if (data.leagueId) {
        navigate(`/league/${data.leagueId}`);
      }
    } catch (err) {
      console.error("Error creating league:", err);
    }
  };

  return (
    <form onSubmit={handleSubmit}>
      <input
        type="text"
        placeholder="League Name"
        value={name}
        onChange={(e) => setName(e.target.value)}
        required
      />
      <button type="submit">Submit</button>
    </form>
  );
}

export default CreateLeagueForm;
