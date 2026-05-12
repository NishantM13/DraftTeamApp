import { createSlice } from "@reduxjs/toolkit";

const leaguesSlice = createSlice({
  name: "league",
  initialState: {
    currentLeague: null,
  },
  reducers: {
    setCurrentLeague(state, action) {
      state.currentLeague = action.payload;
    },
    updateLeagueWeek(state, action) {
      if (state.currentLeague) {
        state.currentLeague.week = action.payload;
      }
    },
    clearLeague(state) {
      state.currentLeague = null;
    },
  },
});

export const { setCurrentLeague, updateLeagueWeek, clearLeague } = leaguesSlice.actions;
export default leaguesSlice.reducer;
