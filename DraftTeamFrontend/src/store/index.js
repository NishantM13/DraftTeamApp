import { configureStore } from "@reduxjs/toolkit";
import userReducer from "./userSlice";
import leagueReducer from "./leaguesSlice";

const store = configureStore({
  reducer: {
    user: userReducer,
    league: leagueReducer,
  },
});

export default store;
