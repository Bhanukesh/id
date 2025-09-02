'use client'

import { useState, useEffect } from "react";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";
import { Button } from "@/components/ui/button";
import { Textarea } from "@/components/ui/textarea";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";

interface PersonalInfo {
    id: number;
    name?: string;
    street?: string;
    city?: string;
    state?: string;
    country?: string;
    zipCode?: string;
    phoneNumber?: string;
    createdAt: string;
}

export default function PersonalInfoPage() {
    const [personalInfos, setPersonalInfos] = useState<PersonalInfo[]>([]);
    const [inputText, setInputText] = useState("");
    const [isLoading, setIsLoading] = useState(false);
    const [selectedInfo, setSelectedInfo] = useState<PersonalInfo | null>(null);

    const handleParseAndCreate = async () => {
        if (!inputText.trim()) return;
        
        setIsLoading(true);
        try {
            const response = await fetch('http://localhost:5518/api/personal-info', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ inputText: inputText }),
            });
            
            if (response.ok) {
                // Refresh the list
                loadPersonalInfos();
                setInputText("");
            }
        } catch (error) {
            console.error('Error creating personal info:', error);
        }
        setIsLoading(false);
    };

    const loadPersonalInfos = async () => {
        try {
            const response = await fetch('http://localhost:5518/api/personal-info');
            if (response.ok) {
                const data = await response.json();
                setPersonalInfos(data);
            }
        } catch (error) {
            console.error('Error loading personal infos:', error);
        }
    };

    const handleDelete = async (id: number) => {
        try {
            const response = await fetch(`http://localhost:5518/api/personal-info/${id}`, {
                method: 'DELETE',
            });
            if (response.ok) {
                loadPersonalInfos();
            }
        } catch (error) {
            console.error('Error deleting personal info:', error);
        }
    };

    const handleViewDetails = async (id: number) => {
        try {
            const response = await fetch(`http://localhost:5518/api/personal-info/${id}`);
            if (response.ok) {
                const data = await response.json();
                setSelectedInfo(data);
            }
        } catch (error) {
            console.error('Error loading personal info details:', error);
        }
    };

    // Load data on component mount
    useEffect(() => {
        loadPersonalInfos();
    }, []);

    return (
        <div className="container mx-auto p-4">
            <h1 className="text-3xl font-bold mb-6">Personal Information Parser</h1>
            
            <Card className="mb-6">
                <CardHeader>
                    <CardTitle>Parse Personal Information</CardTitle>
                    <CardDescription>
                        Enter text containing personal information (name, address, phone, etc.) and the AI will extract and structure it.
                    </CardDescription>
                </CardHeader>
                <CardContent>
                    <div className="space-y-4">
                        <Textarea
                            placeholder="Example: My name is Jim Croce, I live in 2944 Monaco dr, Manchester, Colorado, USA, 92223. My phone number is 893-366-8888."
                            value={inputText}
                            onChange={(e) => setInputText(e.target.value)}
                            rows={3}
                        />
                        <Button 
                            onClick={handleParseAndCreate} 
                            disabled={isLoading || !inputText.trim()}
                        >
                            {isLoading ? "Processing..." : "Parse & Save"}
                        </Button>
                    </div>
                </CardContent>
            </Card>

            <Card>
                <CardHeader>
                    <CardTitle>Stored Personal Information</CardTitle>
                    <CardDescription>
                        Click &quot;View Details&quot; to see the full parsed information for any record.
                    </CardDescription>
                </CardHeader>
                <CardContent>
                    {personalInfos.length === 0 ? (
                        <p className="text-gray-500">No personal information stored yet. Try parsing some text above!</p>
                    ) : (
                        <Table>
                            <TableHeader>
                                <TableRow>
                                    <TableHead>ID</TableHead>
                                    <TableHead>Name</TableHead>
                                    <TableHead>City</TableHead>
                                    <TableHead>Phone</TableHead>
                                    <TableHead>Created</TableHead>
                                    <TableHead>Actions</TableHead>
                                </TableRow>
                            </TableHeader>
                            <TableBody>
                                {personalInfos.map((info) => (
                                    <TableRow key={info.id}>
                                        <TableCell>{info.id}</TableCell>
                                        <TableCell>{info.name || '-'}</TableCell>
                                        <TableCell>{info.city || '-'}</TableCell>
                                        <TableCell>{info.phoneNumber || '-'}</TableCell>
                                        <TableCell>{new Date(info.createdAt).toLocaleDateString()}</TableCell>
                                        <TableCell>
                                            <div className="space-x-2">
                                                <Button 
                                                    variant="outline" 
                                                    size="sm"
                                                    onClick={() => handleViewDetails(info.id)}
                                                >
                                                    View Details
                                                </Button>
                                                <Button 
                                                    variant="destructive" 
                                                    size="sm"
                                                    onClick={() => handleDelete(info.id)}
                                                >
                                                    Delete
                                                </Button>
                                            </div>
                                        </TableCell>
                                    </TableRow>
                                ))}
                            </TableBody>
                        </Table>
                    )}
                </CardContent>
            </Card>

            {selectedInfo && (
                <Card className="mt-6">
                    <CardHeader>
                        <CardTitle>Personal Information Details (ID: {selectedInfo.id})</CardTitle>
                        <Button 
                            variant="outline" 
                            className="w-fit"
                            onClick={() => setSelectedInfo(null)}
                        >
                            Close Details
                        </Button>
                    </CardHeader>
                    <CardContent>
                        <div className="grid grid-cols-2 gap-4">
                            <div><strong>Name:</strong> {selectedInfo.name || 'Not provided'}</div>
                            <div><strong>Street:</strong> {selectedInfo.street || 'Not provided'}</div>
                            <div><strong>City:</strong> {selectedInfo.city || 'Not provided'}</div>
                            <div><strong>State:</strong> {selectedInfo.state || 'Not provided'}</div>
                            <div><strong>Country:</strong> {selectedInfo.country || 'Not provided'}</div>
                            <div><strong>Zip Code:</strong> {selectedInfo.zipCode || 'Not provided'}</div>
                            <div><strong>Phone:</strong> {selectedInfo.phoneNumber || 'Not provided'}</div>
                            <div><strong>Created:</strong> {new Date(selectedInfo.createdAt).toLocaleString()}</div>
                        </div>
                    </CardContent>
                </Card>
            )}
        </div>
    );
}