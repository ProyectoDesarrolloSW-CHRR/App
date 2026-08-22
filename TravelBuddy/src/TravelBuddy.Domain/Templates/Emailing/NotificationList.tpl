<!DOCTYPE html>
<html lang="es">
    <head>
        <meta charset="UTF-8">
        <meta name="viewport" content="width=device-width, initial-scale=1.0">
        <title>Events in your favorite destinations</title>
    </head>
    <body style="margin: 0; padding: 0; background-color: #f4f6f9; font-family: 'Segoe UI', Helvetica, Arial, sans-serif; color: #333333;">
        <table cellpadding="0" cellspacing="0" width="100%" style="background-color: #f4f6f9; padding: 20px 0;">
            <tr>
                <td align="center">
                    <table cellpadding="0" cellspacing="0" width="600" style="background-color: #ffffff; border-radius: 8px; overflow: hidden; box-shadow: 0 4px 10px rgba(0,0,0,0.05);">
                        <tr>
                            <td style="background-color: #4A90E2; padding: 30px; text-align: center;">
                                <h1 style="color: #ffffff; margin: 0; font-size: 24px; font-weight: 600;">Novelties in your destinations!</h1>
                            </td>
                        </tr>
                        <tr>
                            <td style="padding: 30px;">
                                <p style="font-size: 16px; line-height: 1.5; margin-top: 0; color: #555555;">
                                    Hi <strong>{{ model.username }}</strong>,
                                </p>
                                <p style="font-size: 15px; line-height: 1.5; color: #666666; margin-bottom: 25px;">
                                    We have selected the upcoming activities and events in the destinations you saved in your favorites for this week:
                                </p>
                                {{ notifications_list = model.notifications }}
                                {{ for notification in notifications_list }}
                                <table cellpadding="0" cellspacing="0" width="100%" style="border: 1px solid #e1e8ed; border-left: 4px solid #4A90E2; border-radius: 6px; margin-bottom: 20px; background-color: #fafbfc;">
                                    <tr>
                                        <td style="padding: 20px;">
                                            <h3 style="margin: 0 0 8px 0; font-size: 16px; color: #2c3e50; font-weight: 600;">
                                                {{ notification.title ?? notification.Title }}
                                            </h3>
                                            <p style="margin: 0 0 15px 0; font-size: 14px; line-height: 1.5; color: #555555;">
                                                {{ notification.message ?? notification.Message }}
                                            </p>
                                        </td>
                                    </tr>
                                </table>
                                {{ end }}
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </body>
</html>
