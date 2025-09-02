import os
import json
from typing import Dict, Optional
from groq import AsyncGroq
from models import PersonalInfoParseResponse
from pydantic_settings import BaseSettings


class GroqSettings(BaseSettings):
    groq_api_key: str = ""
    groq_model: str = "llama-3.1-8b-instant"
    
    class Config:
        env_file = ".env"


settings = GroqSettings()


class PersonalInfoParser:
    def __init__(self):
        if not settings.groq_api_key:
            raise ValueError("GROQ_API_KEY environment variable is not set")
        
        self.client = AsyncGroq(api_key=settings.groq_api_key)
        self.model = settings.groq_model
    
    async def parse_personal_info(self, input_text: str) -> PersonalInfoParseResponse:
        system_prompt = """You are a personal information parser. Extract personal information from the given text and return it as a JSON object.

Extract the following fields if they exist in the text:
- name: Full name of the person
- street: Street address (street number and street name)
- city: City name
- state: State or province
- country: Country name
- zip_code: Postal/zip code
- phone_number: Phone number

Return ONLY a valid JSON object with these fields. Use null for any field not found in the input.
Do not include any explanation or additional text.

Example input: "My name is John Doe, I live at 123 Main St, Los Angeles, California, USA, 90210. My phone is 555-123-4567."
Example output: {"name": "John Doe", "street": "123 Main St", "city": "Los Angeles", "state": "California", "country": "USA", "zip_code": "90210", "phone_number": "555-123-4567"}"""
        
        try:
            response = await self.client.chat.completions.create(
                model=self.model,
                messages=[
                    {"role": "system", "content": system_prompt},
                    {"role": "user", "content": f"Extract personal information from: {input_text}"}
                ],
                temperature=0.1,
                max_tokens=300
            )
            
            result = response.choices[0].message.content.strip()
            
            # Parse the JSON response
            try:
                parsed_data = json.loads(result)
                return PersonalInfoParseResponse(
                    name=parsed_data.get("name"),
                    street=parsed_data.get("street"),
                    city=parsed_data.get("city"),
                    state=parsed_data.get("state"),
                    country=parsed_data.get("country"),
                    zip_code=parsed_data.get("zip_code"),
                    phone_number=parsed_data.get("phone_number")
                )
            except json.JSONDecodeError:
                print(f"Failed to parse JSON response: {result}")
                return PersonalInfoParseResponse()
            
        except Exception as e:
            print(f"Error parsing personal info: {e}")
            return PersonalInfoParseResponse()


# Singleton instance
parser = None

def get_parser() -> PersonalInfoParser:
    global parser
    if parser is None:
        parser = PersonalInfoParser()
    return parser
