# 🎧 Elysian Whispers - DevOps Playlist Automation

## 🔧 Project Overview
This project automates the detection, analysis, and publishing of new tracks added to a YouTube Music playlist ("Elysian Whispers"). It uses Azure Functions, OpenAI's GPT-4 API, and Facebook Graph API to create an AI-powered music sharing pipeline.

---

## 📐 Architecture & Workflow

1. **Playlist Monitoring**  
   - YouTube Data API v3 fetches current playlist items
   - Azure Function checks for new video IDs by comparing with previous state

2. **AI-Powered Analysis**  
   - For each new song, a prompt is sent to OpenAI (GPT-4 Turbo)
   - ChatGPT responds with a short music analysis / commentary

3. **Social Media Posting**  
   - Facebook Graph API posts the song link and ChatGPT’s description to a Facebook Page

4. **Storage**  
   - Azure Blob or Table Storage holds previous playlist snapshot for comparison

---

## 🧰 Tech Stack

| Component         | Technology                |
|------------------|---------------------------|
| Cloud Platform   | Microsoft Azure           |
| Function Hosting | Azure Functions (.NET)    |
| Storage          | Azure Blob / Table        |
| AI Integration   | OpenAI API (GPT-4 Turbo)  |
| API Integration  | Facebook Graph API        |
| Auth & Secrets   | Azure App Settings / KV   |
| Monitoring       | Azure Application Insights|

---

## 🚀 DevOps Features

- **CI/CD Ready**
  - GitHub Actions or Azure DevOps Pipelines for deployment
  - Azure Functions Core Tools for local dev and deploy

- **Environment Management**
  - App Settings / Key Vault for API keys and secrets

- **Logging and Monitoring**
  - Azure Application Insights for telemetry and troubleshooting

---

## 📌 Use Case
A hands-free way for content creators, music curators, and tech-savvy fans to:
- Automatically highlight new music
- Get insightful AI-generated thoughts on each track
- Share it effortlessly on social media

---

## 🧠 Future Enhancements
- Multi-platform posting (Instagram, X/Twitter)
- Sentiment/tone customization via prompt tuning
- Dashboard to track post history and analytics

---

**Crafted by a human ear. Narrated by an AI mind. Posted by automation.**
