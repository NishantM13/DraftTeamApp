import { useSelector } from "react-redux";
import api from "../services/api";

function ManageCalculateForm({ leagueId, onSuccess }) {
  const week = useSelector((state) => state.league.currentLeague?.week);

  const handleSubmit = async (e) => {
    e.preventDefault();

    try {
      await api.post(`/Stats/${leagueId}/calculate/${week}`);
      if (onSuccess) onSuccess();
    } catch (err) {
      console.error("Error calculating:", err);
    }
  };

  return (
    <form onSubmit={handleSubmit} style={{ textAlign: "center" }}>
      <p>Are you sure you want to calculate for week {week}?</p>
      <button type="submit">Calculate</button>
    </form>
  );
}

export default ManageCalculateForm;
