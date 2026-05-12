import React, { useState } from "react";
import { useParams } from "react-router-dom";
import FormOverlay from "../components/FormOverlay";
import ManageAthletesForm from "../components/ManageAthletesForm";
import ManageStatsForm from "../components/ManageStatsForm";
import ManageCalculateForm from "../components/ManageCalculateForm";
import ManagePerformanceForm from "../components/ManagePerformanceForm";

const ManageLeaguePage = () => {
  const { leagueId } = useParams();
  const [openAthletes, setOpenAthletes] = useState(false);
  const [openStats, setOpenStats] = useState(false);
  const [openPerformance, setOpenPerformance] = useState(false);
  const [openCalculate, setOpenCalculate] = useState(false);

  return (
    <div style={{ padding: "20px" }}>
      <h1>Manage League</h1>

      <div style={{ display: "flex", gap: "12px", marginBottom: "20px" }}>
        <button onClick={() => setOpenAthletes(true)}>Athletes</button>
        <button onClick={() => setOpenStats(true)}>Stats</button>
        <button onClick={() => setOpenPerformance(true)}>Performance</button>
        <button onClick={() => setOpenCalculate(true)}>Calculate</button>
      </div>

      {openAthletes && (
        <FormOverlay onClose={() => setOpenAthletes(false)} header="Manage Athletes">
          <ManageAthletesForm leagueId={leagueId} onSuccess={() => setOpenAthletes(false)} />
        </FormOverlay>
      )}

      {openStats && (
        <FormOverlay onClose={() => setOpenStats(false)} header="Manage Stats">
          <ManageStatsForm leagueId={leagueId} onSuccess={() => setOpenStats(false)} />
        </FormOverlay>
      )}

      {openPerformance && (
        <FormOverlay onClose={() => setOpenPerformance(false)} header="Manage Performance">
          <ManagePerformanceForm leagueId={leagueId} onSuccess={() => setOpenPerformance(false)} />
        </FormOverlay>
      )}

      {openCalculate && (
        <FormOverlay onClose={() => setOpenCalculate(false)} header="Calculate League">
          <ManageCalculateForm leagueId={leagueId} onSuccess={() => setOpenCalculate(false)} />
        </FormOverlay>
      )}
    </div>
  );
};

export default ManageLeaguePage;
