from fastapi import FastAPI, HTTPException
from fastapi.middleware.cors import CORSMiddleware
from fastapi.responses import RedirectResponse
from models import PersonalInfoParseRequest, PersonalInfoParseResponse
from groq_service import get_parser

app = FastAPI(title="Personal Info API", version="v1", docs_url="/swagger", redoc_url="/redoc")
app.title = "Personal Info API"
app.version = "v1"
app.description = "Personal Information Parsing API"

# Configure CORS to allow all origins
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],  # Allow all origins
    allow_credentials=True,
    allow_methods=["*"],  # Allow all HTTP methods
    allow_headers=["*"],  # Allow all headers
)

# Send interactive user to swagger page by default
@app.get("/")
async def redirect_to_swagger():
    return RedirectResponse(url="/swagger")

# Personal info parsing endpoint
@app.post("/api/personal-info/parse", response_model=PersonalInfoParseResponse)
async def parse_personal_info(request: PersonalInfoParseRequest):
    """
    Parse personal information from text input.
    Uses Groq API to extract structured data from unstructured text.
    """
    try:
        parser = get_parser()
        result = await parser.parse_personal_info(request.input_text)
        return result
    except ValueError as e:
        raise HTTPException(status_code=500, detail=str(e))
    except Exception as e:
        raise HTTPException(status_code=500, detail=f"Parsing failed: {str(e)}")