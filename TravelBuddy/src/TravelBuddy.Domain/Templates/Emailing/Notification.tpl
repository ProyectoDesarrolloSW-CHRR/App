<div style="background-color: #f4f6f9; padding: 20px; font-family: 'Segoe UI', Helvetica, Arial, sans-serif; color: #333333;">
    <div style="max-width: 600px; margin: 0 auto; background-color: #ffffff; border-radius: 8px; overflow: hidden; box-shadow: 0 4px 10px rgba(0,0,0,0.05);">
        <div style="background-color: #4A90E2; padding: 25px; text-align: center;">
            <h2 style="color: #ffffff; margin: 0; font-size: 20px; font-weight: 600;">{{ title ?? Title ?? model.title ?? model.Title }}</h2>
        </div>
        <div style="padding: 30px;">
            <p style="font-size: 16px; line-height: 1.5; margin-top: 0; color: #555555;">
                Hi <strong>{{ model.username }}</strong>,
            </p>
            <p style="font-size: 15px; line-height: 1.5; color: #666666; margin-bottom: 20px;">
                We found a new event in your saved destinations:
            </p>
            <p style="font-size: 15px; line-height: 1.5; color: #333333; background-color: #fafbfc; border: 1px solid #e1e8ed; border-left: 4px solid #4A90E2; padding: 15px; border-radius: 6px; margin: 0;">
                {{ model.message }}
            </p>
        </div>
    </div>
</div>
