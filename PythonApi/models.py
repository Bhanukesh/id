from pydantic import BaseModel
from typing import Optional


class PersonalInfoParseRequest(BaseModel):
    input_text: str


class PersonalInfoParseResponse(BaseModel):
    name: Optional[str] = None
    street: Optional[str] = None
    city: Optional[str] = None
    state: Optional[str] = None
    country: Optional[str] = None
    zip_code: Optional[str] = None
    phone_number: Optional[str] = None