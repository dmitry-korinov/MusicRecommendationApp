import { useState } from 'react';

type Message = {
    role: 'user' | 'bot';
    text: string;
    recommendations?: Recommendation[];
};

type Recommendation = {
    artist: string;
    releaseName: string;
    releaseDate: number;
    description: string;
    reviews: string[];
    tags: string[];
};

function App() {
    const [messages, setMessages] = useState<Message[]>([]);
    const [input, setInput] = useState('');
    const [loading, setLoading] = useState(false);

    const sendMessage = async () => {
        if (!input.trim()) return;
        const userMsg: Message = { role: 'user', text: input };
        setMessages(prev => [...prev, userMsg]);
        setInput('');
        setLoading(true);

        const res = await fetch(`/api/chat/ask`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ message: input }),
        });
        const data = await res.json();
        
        const botMessage: Message = { role: 'bot', text: data.response };
        
        // Try to parse JSON recommendations from response
        try {
            const json = JSON.parse(data.response);
            if (Array.isArray(json) && json.length > 0 && json[0].artist) {
                botMessage.recommendations = json;
                // Don't show raw JSON, show structured format instead
                botMessage.text = '';
            }
        } catch {
            // If not JSON, keep the raw text
        }
        
        setMessages(prev => [...prev, botMessage]);
        setLoading(false);
    };

    return (
        <div style={{ maxWidth: 800, margin: '40px auto', fontFamily: 'sans-serif' }}>
            <h2>🎵 Music Recommendation AI</h2>
            <div style={{ border: '1px solid #ccc', padding: 16, minHeight: 300, marginBottom: 8, maxHeight: 600, overflowY: 'auto' }}>
                {messages.map((m, i) => (
                    <div key={i}>
                        {m.role === 'user' ? (
                            <p style={{ color: 'blue' }}>
                                <strong>You:</strong> {m.text}
                            </p>
                        ) : (
                            <>
                                {m.recommendations ? (
                                    <div style={{ color: 'green' }}>
                                        <strong>Bot Recommendations:</strong>
                                        {m.recommendations.map((rec, idx) => (
                                            <div key={idx} style={{
                                                borderLeft: '4px solid #2ecc71',
                                                paddingLeft: 12,
                                                marginTop: 12,
                                                paddingBottom: 12
                                            }}>
                                                <h4 style={{ margin: '0 0 6px 0', color: '#27ae60' }}>
                                                    {rec.artist} — {rec.releaseName} ({rec.releaseDate})
                                                </h4>
                                                <p style={{ marginTop: 6, marginBottom: 4, fontSize: '0.95em' }}>
                                                    <strong>Description:</strong> {rec.description}
                                                </p>
                                                {rec.reviews && rec.reviews.length > 0 && (
                                                    <div style={{ marginTop: 2, marginBottom: 4, fontSize: '0.95em' }}>
                                                        <strong>Review{rec.reviews.length > 1 ? 's' : ''}:</strong>
                                                        {rec.reviews.map((review, r) => (
                                                            <p key={r} style={{ marginTop: 4, marginBottom: 4, marginLeft: 12, fontStyle: 'italic', color: '#555' }}>
                                                                "{review}"
                                                            </p>
                                                        ))}
                                                    </div>
                                                )}
                                                <p style={{ margin: '4px 0', fontSize: '0.9em' }}>
                                                    <strong>Tags:</strong>{' '}
                                                    {rec.tags.map((tag, t) => (
                                                        <span key={t} style={{
                                                            display: 'inline-block',
                                                            backgroundColor: '#ecf0f1',
                                                            padding: '2px 8px',
                                                            borderRadius: 4,
                                                            marginRight: 4,
                                                            fontSize: '0.85em'
                                                        }}>
                                                            {tag}
                                                        </span>
                                                    ))}
                                                </p>
                                            </div>
                                        ))}
                                    </div>
                                ) : (
                                    <p style={{ color: 'green' }}>
                                        <strong>Bot:</strong> {m.text}
                                    </p>
                                )}
                            </>
                        )}
                    </div>
                ))}
                {loading && <p style={{ color: 'gray' }}>🤖 Bot is thinking...</p>}
            </div>
            <input
                value={input}
                onChange={e => setInput(e.target.value)}
                onKeyDown={e => e.key === 'Enter' && sendMessage()}
                style={{ width: '80%', padding: 8 }}
                placeholder="Ask for music recommendations..."
            />
            <button onClick={sendMessage} style={{ padding: '8px 16px', marginLeft: 8 }}>
                Send
            </button>
        </div>
    );
}

export default App;