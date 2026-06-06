import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import './index.css'
import App from './App.jsx'
import axios from 'axios';

// هذا السطر يخبر Axios بإرسال واستقبال الكوكيز (التوكن المحمي) في كل طلب
axios.defaults.withCredentials = true; 
axios.defaults.baseURL = 'https://localhost:7234/api';

createRoot(document.getElementById('root')).render(
  <StrictMode>
    <App />
  </StrictMode>,
)
