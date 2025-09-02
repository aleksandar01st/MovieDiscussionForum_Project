import { useState } from "react";
import { Routes, Route } from "react-router-dom";
import Navbar from "./components/Navbar";
import Home from "./pages/Home";
import Discussion from "./pages/Discussion";
import NewDiscussion from "./pages/NewDiscussion";
import HealthStatus from "./pages/HealthStatus";
import Login from "./pages/Login";
import Register from "./pages/Register";
import UpdateAccount from "./pages/UpdateAccount";
import EditDiscussion from "./pages/EditDiscussion";
import "./assets/App.css";

function App() {
  const [currentUser, setCurrentUser] = useState(
    JSON.parse(localStorage.getItem("user") || "null")
  );

  return (
    <div>
      <Navbar user={currentUser} setUser={setCurrentUser} />
      <main>
        <Routes>
          <Route path="/" element={<Home />} />
          <Route path="/discussion/:discussionId" element={<Discussion />} />
          <Route path="/new-discussion" element={<NewDiscussion />} />
          <Route path="/health-status" element={<HealthStatus />} />
          <Route path="/login" element={<Login setUser={setCurrentUser} />} />
          <Route path="/register" element={<Register />} />
          <Route path="/update-account" element={<UpdateAccount />} />
          <Route path="/edit-discussion/:id" element={<EditDiscussion />} />
        </Routes>
      </main>
    </div>
  );
}

export default App;
