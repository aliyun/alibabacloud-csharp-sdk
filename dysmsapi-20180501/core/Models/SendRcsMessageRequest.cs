// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20180501.Models
{
    public class SendRcsMessageRequest : TeaModel {
        /// <summary>
        /// <para>The RCS agent ID used to send the message. Specify the platform agent ID under the current account. The ID must be exactly 20 Unicode code points in length and cannot consist entirely of whitespace characters. Do not specify the ID assigned by the supplier.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RCSAGENT000000000001</para>
        /// </summary>
        [NameInMap("AgentId")]
        [Validation(Required=false)]
        public string AgentId { get; set; }

        /// <summary>
        /// <para>The message content. You must specify the Type parameter and the corresponding content. If you use an SDK, pass the content object. If you construct an RPC request, serialize the content into a UTF-8 JSON string and encode it once according to the signature rules. The maximum size of the content after platform conversion is 250,000 bytes, which includes buttons, links, and escape characters, but excludes the media files themselves and the Extra parameter.</para>
        /// </summary>
        [NameInMap("Content")]
        [Validation(Required=false)]
        public SendRcsMessageRequestContent Content { get; set; }
        public class SendRcsMessageRequestContent : TeaModel {
            /// <summary>
            /// <para>The image or video of the standalone media message. This parameter is required when Type is set to MEDIA. Specify the ContentInfo parameter and omit the Height parameter.</para>
            /// </summary>
            [NameInMap("Media")]
            [Validation(Required=false)]
            public SendRcsMessageRequestContentMedia Media { get; set; }
            public class SendRcsMessageRequestContentMedia : TeaModel {
                /// <summary>
                /// <para>The media file information. Provide the URL of the original file. You can also provide the URL of the thumbnail.</para>
                /// </summary>
                [NameInMap("ContentInfo")]
                [Validation(Required=false)]
                public SendRcsMessageRequestContentMediaContentInfo ContentInfo { get; set; }
                public class SendRcsMessageRequestContentMediaContentInfo : TeaModel {
                    /// <summary>
                    /// <para>The public HTTPS URL of the media file. This parameter is required. The URL can contain up to 2,048 characters. Omit the port or use port 443 to ensure that the file can be downloaded without logon. Do not include user credentials, control characters, or URL fragments.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para><a href="https://example.com/media/appointment.jpg">https://example.com/media/appointment.jpg</a></para>
                    /// </summary>
                    [NameInMap("FileUrl")]
                    [Validation(Required=false)]
                    public string FileUrl { get; set; }

                    /// <summary>
                    /// <para>The public HTTPS URL of the thumbnail. The URL can contain up to 2,048 characters. Omit the port or use port 443 to ensure that the file can be downloaded without logon. Do not include user credentials, control characters, or URL fragments.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para><a href="https://example.com/media/appointment-thumb.jpg">https://example.com/media/appointment-thumb.jpg</a></para>
                    /// </summary>
                    [NameInMap("ThumbnailUrl")]
                    [Validation(Required=false)]
                    public string ThumbnailUrl { get; set; }

                }

                /// <summary>
                /// <para>The media height applies only to media in cards. Omit this field when you send a standalone media message. Do not pass the card height example to this field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>MEDIUM</para>
                /// </summary>
                [NameInMap("Height")]
                [Validation(Required=false)]
                public string Height { get; set; }

            }

            /// <summary>
            /// <para>The rich media card. If Type is CARD, specify only StandaloneCard. If Type is CAROUSEL, specify only CarouselCard.</para>
            /// </summary>
            [NameInMap("RichCard")]
            [Validation(Required=false)]
            public SendRcsMessageRequestContentRichCard RichCard { get; set; }
            public class SendRcsMessageRequestContentRichCard : TeaModel {
                /// <summary>
                /// <para>The carousel card. When sending a carousel message, specify the card width in CardWidth and the list of cards in CardContents.</para>
                /// </summary>
                [NameInMap("CarouselCard")]
                [Validation(Required=false)]
                public SendRcsMessageRequestContentRichCardCarouselCard CarouselCard { get; set; }
                public class SendRcsMessageRequestContentRichCardCarouselCard : TeaModel {
                    /// <summary>
                    /// <para>The list of cards arranged in display order, containing 2 to 10 cards. Each card must include at least a title or media.</para>
                    /// </summary>
                    [NameInMap("CardContents")]
                    [Validation(Required=false)]
                    public List<SendRcsMessageRequestContentRichCardCarouselCardCardContents> CardContents { get; set; }
                    public class SendRcsMessageRequestContentRichCardCarouselCardCardContents : TeaModel {
                        /// <summary>
                        /// <para>The descriptive text of the card, such as appointment notes. Maximum of 2,000 characters.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Please arrive at the store 10 minutes in advance</para>
                        /// </summary>
                        [NameInMap("Description")]
                        [Validation(Required=false)]
                        public string Description { get; set; }

                        /// <summary>
                        /// <para>The image or video displayed in the card. When using media, specify both ContentInfo and Height.</para>
                        /// </summary>
                        [NameInMap("Media")]
                        [Validation(Required=false)]
                        public SendRcsMessageRequestContentRichCardCarouselCardCardContentsMedia Media { get; set; }
                        public class SendRcsMessageRequestContentRichCardCarouselCardCardContentsMedia : TeaModel {
                            /// <summary>
                            /// <para>The media file information. Provide the URL of the original file. You can also provide the URL of the thumbnail.</para>
                            /// </summary>
                            [NameInMap("ContentInfo")]
                            [Validation(Required=false)]
                            public SendRcsMessageRequestContentRichCardCarouselCardCardContentsMediaContentInfo ContentInfo { get; set; }
                            public class SendRcsMessageRequestContentRichCardCarouselCardCardContentsMediaContentInfo : TeaModel {
                                /// <summary>
                                /// <para>The public HTTPS URL of the media file. This parameter is required. The URL can contain up to 2,048 characters. Omit the port or use port 443 to ensure that the file can be downloaded without logon. Do not include user credentials, control characters, or URL fragments.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para><a href="https://example.com/media/appointment.jpg">https://example.com/media/appointment.jpg</a></para>
                                /// </summary>
                                [NameInMap("FileUrl")]
                                [Validation(Required=false)]
                                public string FileUrl { get; set; }

                                /// <summary>
                                /// <para>The public HTTPS URL of the thumbnail. The URL can contain up to 2,048 characters. Omit the port or use port 443 to ensure that the file can be downloaded without logon. Do not include user credentials, control characters, or URL fragments.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para><a href="https://example.com/media/appointment-thumb.jpg">https://example.com/media/appointment-thumb.jpg</a></para>
                                /// </summary>
                                [NameInMap("ThumbnailUrl")]
                                [Validation(Required=false)]
                                public string ThumbnailUrl { get; set; }

                            }

                            /// <summary>
                            /// <para>The height of the media in the card. This parameter is required when media is used. Valid values: SHORT, MEDIUM, and TALL. If CardWidth is set to SMALL, only SHORT and MEDIUM are supported.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>MEDIUM</para>
                            /// </summary>
                            [NameInMap("Height")]
                            [Validation(Required=false)]
                            public string Height { get; set; }

                        }

                        /// <summary>
                        /// <para>The list of suggestions for the current card. Each card supports up to 4 suggestions, which are counted separately from message-level suggestions. For each item, select a suggested reply or an action button.</para>
                        /// </summary>
                        [NameInMap("Suggestions")]
                        [Validation(Required=false)]
                        public List<SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestions> Suggestions { get; set; }
                        public class SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestions : TeaModel {
                            /// <summary>
                            /// <para>The action button. This parameter and the Reply parameter are mutually exclusive. Specify the Text and PostbackData parameters, and then select an action from opening a URL, dialing a number, viewing a location, sharing a location, or creating a calendar event.</para>
                            /// </summary>
                            [NameInMap("Action")]
                            [Validation(Required=false)]
                            public SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsAction Action { get; set; }
                            public class SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsAction : TeaModel {
                                /// <summary>
                                /// <para>Invites the user to create a calendar event. Specify the event title, start time, and end time. You can also add a description.</para>
                                /// </summary>
                                [NameInMap("CreateCalendarEventAction")]
                                [Validation(Required=false)]
                                public SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsActionCreateCalendarEventAction CreateCalendarEventAction { get; set; }
                                public class SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsActionCreateCalendarEventAction : TeaModel {
                                    /// <summary>
                                    /// <para>The supplementary description of the calendar event, such as notes for visiting the store. The description can contain up to 500 characters.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>Please arrive at the store 10 minutes in advance</para>
                                    /// </summary>
                                    [NameInMap("Description")]
                                    [Validation(Required=false)]
                                    public string Description { get; set; }

                                    /// <summary>
                                    /// <para>The end time of the event. Specify the number of milliseconds that have elapsed since 00:00:00 UTC on January 1, 1970. The end time must be later than the start time.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>1796094000000</para>
                                    /// </summary>
                                    [NameInMap("EndTime")]
                                    [Validation(Required=false)]
                                    public long? EndTime { get; set; }

                                    /// <summary>
                                    /// <para>The start time of the event. Specify the number of milliseconds that have elapsed since 00:00:00 UTC on January 1, 1970. Convert the time to a timestamp based on the time zone of the appointment location.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>1796090400000</para>
                                    /// </summary>
                                    [NameInMap("StartTime")]
                                    [Validation(Required=false)]
                                    public long? StartTime { get; set; }

                                    /// <summary>
                                    /// <para>The title of the calendar event, such as store appointment. This parameter is required when you create a calendar event. The title can contain up to 100 characters.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>Store appointment</para>
                                    /// </summary>
                                    [NameInMap("Title")]
                                    [Validation(Required=false)]
                                    public string Title { get; set; }

                                }

                                /// <summary>
                                /// <para>Opens the dialer interface. If you select this action, specify the target number in the PhoneNumber parameter.</para>
                                /// </summary>
                                [NameInMap("DialAction")]
                                [Validation(Required=false)]
                                public SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsActionDialAction DialAction { get; set; }
                                public class SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsActionDialAction : TeaModel {
                                    /// <summary>
                                    /// <para>The phone number used by the dial button. The number can contain only digits, plus signs (+), asterisks (*), and number signs (#). You can specify a short code supported by the service.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>+12025550124</para>
                                    /// </summary>
                                    [NameInMap("PhoneNumber")]
                                    [Validation(Required=false)]
                                    public string PhoneNumber { get; set; }

                                }

                                /// <summary>
                                /// <para>The fallback HTTPS URL that is opened when the terminal cannot perform the specified action. The URL can contain up to 2,048 characters. Do not include user credentials or control characters.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para><a href="https://example.com/appointments/APPT-001">https://example.com/appointments/APPT-001</a></para>
                                /// </summary>
                                [NameInMap("FallbackUrl")]
                                [Validation(Required=false)]
                                public string FallbackUrl { get; set; }

                                /// <summary>
                                /// <para>Opens the specified web page. Specify the Url parameter. You can use the Application parameter to specify how the URL is opened.</para>
                                /// </summary>
                                [NameInMap("OpenUrlAction")]
                                [Validation(Required=false)]
                                public SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsActionOpenUrlAction OpenUrlAction { get; set; }
                                public class SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsActionOpenUrlAction : TeaModel {
                                    /// <summary>
                                    /// <para>The method used to open the link. BROWSER indicates that a browser is used. WEBVIEW indicates that an in-app web page is used. If you select WEBVIEW, you must also specify WebviewViewMode.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>WEBVIEW</para>
                                    /// </summary>
                                    [NameInMap("Application")]
                                    [Validation(Required=false)]
                                    public string Application { get; set; }

                                    /// <summary>
                                    /// <para>The description of the in-app web page. You can specify this parameter only when Application is set to WEBVIEW. The description can contain up to 2,048 characters.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>Appointment details</para>
                                    /// </summary>
                                    [NameInMap("Description")]
                                    [Validation(Required=false)]
                                    public string Description { get; set; }

                                    /// <summary>
                                    /// <para>The HTTP or HTTPS URL that is opened after the user clicks the button. The URL can contain up to 2,048 characters. Do not include user credentials or control characters.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para><a href="https://example.com/appointments/APPT-001">https://example.com/appointments/APPT-001</a></para>
                                    /// </summary>
                                    [NameInMap("Url")]
                                    [Validation(Required=false)]
                                    public string Url { get; set; }

                                    /// <summary>
                                    /// <para>The display mode of the in-app web page. This parameter is required when Application is set to WEBVIEW. Valid values: FULL (full screen), HALF (half screen), and TALL (tall screen). Omit this parameter if a browser is used.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>HALF</para>
                                    /// </summary>
                                    [NameInMap("WebviewViewMode")]
                                    [Validation(Required=false)]
                                    public string WebviewViewMode { get; set; }

                                }

                                /// <summary>
                                /// <para>The business data returned when the user clicks the action button. Encode 1 to 1,536 bytes of data into a standard Base64 string. Retain the required equal signs at the end. The encoded string can contain up to 2,048 characters.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>dmlldw==</para>
                                /// </summary>
                                [NameInMap("PostbackData")]
                                [Validation(Required=false)]
                                public string PostbackData { get; set; }

                                /// <summary>
                                /// <para>Invites the user to share the current location. If you select this action, pass an empty object {}. The user decides whether to share the location.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>{}</para>
                                /// </summary>
                                [NameInMap("ShareLocationAction")]
                                [Validation(Required=false)]
                                public Dictionary<string, object> ShareLocationAction { get; set; }

                                /// <summary>
                                /// <para>The text displayed on the action button, such as view appointment. This parameter is required when you set an action. The text can contain up to 25 characters.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>View appointment</para>
                                /// </summary>
                                [NameInMap("Text")]
                                [Validation(Required=false)]
                                public string Text { get; set; }

                                /// <summary>
                                /// <para>Opens a map to view the specified location. Specify the latitude and longitude by using LatLong, or search for a place by using Query. You can specify only one of them.</para>
                                /// </summary>
                                [NameInMap("ViewLocationAction")]
                                [Validation(Required=false)]
                                public SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsActionViewLocationAction ViewLocationAction { get; set; }
                                public class SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsActionViewLocationAction : TeaModel {
                                    /// <summary>
                                    /// <para>The name of the place displayed on the map marker, such as the store name. The label can contain up to 2,048 characters.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>Sample store</para>
                                    /// </summary>
                                    [NameInMap("Label")]
                                    [Validation(Required=false)]
                                    public string Label { get; set; }

                                    /// <summary>
                                    /// <para>The latitude and longitude of the destination. Specify both Latitude and Longitude. If you use coordinates, omit the Query parameter.</para>
                                    /// </summary>
                                    [NameInMap("LatLong")]
                                    [Validation(Required=false)]
                                    public SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsActionViewLocationActionLatLong LatLong { get; set; }
                                    public class SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsActionViewLocationActionLatLong : TeaModel {
                                        /// <summary>
                                        /// <para>The latitude of the destination, in degrees. Valid values: -90 to 90. A positive value indicates north latitude, and a negative value indicates south latitude.</para>
                                        /// 
                                        /// <b>Example:</b>
                                        /// <para>1.2868</para>
                                        /// </summary>
                                        [NameInMap("Latitude")]
                                        [Validation(Required=false)]
                                        public double? Latitude { get; set; }

                                        /// <summary>
                                        /// <para>The longitude of the destination, in degrees. Valid values: -180 to 180. A positive value indicates east longitude, and a negative value indicates west longitude.</para>
                                        /// 
                                        /// <b>Example:</b>
                                        /// <para>103.8545</para>
                                        /// </summary>
                                        [NameInMap("Longitude")]
                                        [Validation(Required=false)]
                                        public double? Longitude { get; set; }

                                    }

                                    /// <summary>
                                    /// <para>The map search keyword, such as a place name or a detailed address. The keyword can contain up to 2,048 characters. This parameter and the LatLong parameter are mutually exclusive.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>Marina Bay, Singapore</para>
                                    /// </summary>
                                    [NameInMap("Query")]
                                    [Validation(Required=false)]
                                    public string Query { get; set; }

                                }

                            }

                            /// <summary>
                            /// <para>The suggested reply. This parameter and the Action parameter are mutually exclusive. Specify the Text parameter for the reply text that the user can select, and the PostbackData parameter used to identify the option.</para>
                            /// </summary>
                            [NameInMap("Reply")]
                            [Validation(Required=false)]
                            public SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsReply Reply { get; set; }
                            public class SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsReply : TeaModel {
                                /// <summary>
                                /// <para>The business data returned when the user selects the suggested reply. Encode 1 to 1,536 bytes of data into a standard Base64 string. Retain the required equal signs at the end. The encoded string can contain up to 2,048 characters.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>Y29uZmlybQ==</para>
                                /// </summary>
                                [NameInMap("PostbackData")]
                                [Validation(Required=false)]
                                public string PostbackData { get; set; }

                                /// <summary>
                                /// <para>The display text of the suggested reply, such as confirm store visit. This parameter is required when you set a suggested reply. The text can contain up to 25 characters.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>Confirm store visit</para>
                                /// </summary>
                                [NameInMap("Text")]
                                [Validation(Required=false)]
                                public string Text { get; set; }

                            }

                            /// <summary>
                            /// <para>Persistent display applies only to message-level suggestions for text messages. For in-card suggestions, omit this field and do not pass PERSISTENT.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>PERSISTENT</para>
                            /// </summary>
                            [NameInMap("SuggestionDisplay")]
                            [Validation(Required=false)]
                            public string SuggestionDisplay { get; set; }

                        }

                        /// <summary>
                        /// <para>The title of the card. Maximum of 200 characters. You must specify at least the title or media.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Appointment reminder</para>
                        /// </summary>
                        [NameInMap("Title")]
                        [Validation(Required=false)]
                        public string Title { get; set; }

                    }

                    /// <summary>
                    /// <para>The width of all cards in the carousel. A value of SMALL indicates narrow cards, and MEDIUM indicates medium-width cards. For narrow cards, the media height cannot be set to TALL.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>MEDIUM</para>
                    /// </summary>
                    [NameInMap("CardWidth")]
                    [Validation(Required=false)]
                    public string CardWidth { get; set; }

                }

                /// <summary>
                /// <para>The standalone card. When sending a standalone card, specify the card orientation in CardOrientation and the card content in CardContent.</para>
                /// </summary>
                [NameInMap("StandaloneCard")]
                [Validation(Required=false)]
                public SendRcsMessageRequestContentRichCardStandaloneCard StandaloneCard { get; set; }
                public class SendRcsMessageRequestContentRichCardStandaloneCard : TeaModel {
                    /// <summary>
                    /// <para>The content of the standalone card. You must provide at least a title or media. You can also add a description and in-card suggestions.</para>
                    /// </summary>
                    [NameInMap("CardContent")]
                    [Validation(Required=false)]
                    public SendRcsMessageRequestContentRichCardStandaloneCardCardContent CardContent { get; set; }
                    public class SendRcsMessageRequestContentRichCardStandaloneCardCardContent : TeaModel {
                        /// <summary>
                        /// <para>The descriptive text of the card, such as appointment notes. Maximum of 2,000 characters.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Please arrive at the store 10 minutes in advance</para>
                        /// </summary>
                        [NameInMap("Description")]
                        [Validation(Required=false)]
                        public string Description { get; set; }

                        /// <summary>
                        /// <para>The image or video displayed in the card. When using media, specify both ContentInfo and Height.</para>
                        /// </summary>
                        [NameInMap("Media")]
                        [Validation(Required=false)]
                        public SendRcsMessageRequestContentRichCardStandaloneCardCardContentMedia Media { get; set; }
                        public class SendRcsMessageRequestContentRichCardStandaloneCardCardContentMedia : TeaModel {
                            /// <summary>
                            /// <para>The media file information. Provide the URL of the original file. You can also provide the URL of the thumbnail.</para>
                            /// </summary>
                            [NameInMap("ContentInfo")]
                            [Validation(Required=false)]
                            public SendRcsMessageRequestContentRichCardStandaloneCardCardContentMediaContentInfo ContentInfo { get; set; }
                            public class SendRcsMessageRequestContentRichCardStandaloneCardCardContentMediaContentInfo : TeaModel {
                                /// <summary>
                                /// <para>The public HTTPS URL of the media file. This parameter is required. The URL can contain up to 2,048 characters. Omit the port or use port 443 to ensure that the file can be downloaded without logon. Do not include user credentials, control characters, or URL fragments.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para><a href="https://example.com/media/appointment.jpg">https://example.com/media/appointment.jpg</a></para>
                                /// </summary>
                                [NameInMap("FileUrl")]
                                [Validation(Required=false)]
                                public string FileUrl { get; set; }

                                /// <summary>
                                /// <para>The public HTTPS URL of the thumbnail. The URL can contain up to 2,048 characters. Omit the port or use port 443 to ensure that the file can be downloaded without logon. Do not include user credentials, control characters, or URL fragments.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para><a href="https://example.com/media/appointment-thumb.jpg">https://example.com/media/appointment-thumb.jpg</a></para>
                                /// </summary>
                                [NameInMap("ThumbnailUrl")]
                                [Validation(Required=false)]
                                public string ThumbnailUrl { get; set; }

                            }

                            /// <summary>
                            /// <para>The height of the media in the card. This parameter is required when media is used. Valid values: SHORT (short), MEDIUM (medium), and TALL (tall).</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>MEDIUM</para>
                            /// </summary>
                            [NameInMap("Height")]
                            [Validation(Required=false)]
                            public string Height { get; set; }

                        }

                        /// <summary>
                        /// <para>The list of suggestions for the current card. Each card supports up to 4 suggestions, which are counted separately from message-level suggestions. For each item, select a suggested reply or an action button.</para>
                        /// </summary>
                        [NameInMap("Suggestions")]
                        [Validation(Required=false)]
                        public List<SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestions> Suggestions { get; set; }
                        public class SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestions : TeaModel {
                            /// <summary>
                            /// <para>The action button. This parameter and the Reply parameter are mutually exclusive. Specify the Text and PostbackData parameters, and then select an action from opening a URL, dialing a number, viewing a location, sharing a location, or creating a calendar event.</para>
                            /// </summary>
                            [NameInMap("Action")]
                            [Validation(Required=false)]
                            public SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsAction Action { get; set; }
                            public class SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsAction : TeaModel {
                                /// <summary>
                                /// <para>Invites the user to create a calendar event. Specify the event title, start time, and end time. You can also add a description.</para>
                                /// </summary>
                                [NameInMap("CreateCalendarEventAction")]
                                [Validation(Required=false)]
                                public SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsActionCreateCalendarEventAction CreateCalendarEventAction { get; set; }
                                public class SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsActionCreateCalendarEventAction : TeaModel {
                                    /// <summary>
                                    /// <para>The supplementary description of the calendar event, such as notes for visiting the store. The description can contain up to 500 characters.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>Please arrive at the store 10 minutes in advance</para>
                                    /// </summary>
                                    [NameInMap("Description")]
                                    [Validation(Required=false)]
                                    public string Description { get; set; }

                                    /// <summary>
                                    /// <para>The end time of the event. Specify the number of milliseconds that have elapsed since 00:00:00 UTC on January 1, 1970. The end time must be later than the start time.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>1796094000000</para>
                                    /// </summary>
                                    [NameInMap("EndTime")]
                                    [Validation(Required=false)]
                                    public long? EndTime { get; set; }

                                    /// <summary>
                                    /// <para>The start time of the event. Specify the number of milliseconds that have elapsed since 00:00:00 UTC on January 1, 1970. Convert the time to a timestamp based on the time zone of the appointment location.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>1796090400000</para>
                                    /// </summary>
                                    [NameInMap("StartTime")]
                                    [Validation(Required=false)]
                                    public long? StartTime { get; set; }

                                    /// <summary>
                                    /// <para>The title of the calendar event, such as store appointment. This parameter is required when you create a calendar event. The title can contain up to 100 characters.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>Store appointment</para>
                                    /// </summary>
                                    [NameInMap("Title")]
                                    [Validation(Required=false)]
                                    public string Title { get; set; }

                                }

                                /// <summary>
                                /// <para>Opens the dialer interface. If you select this action, specify the target number in the PhoneNumber parameter.</para>
                                /// </summary>
                                [NameInMap("DialAction")]
                                [Validation(Required=false)]
                                public SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsActionDialAction DialAction { get; set; }
                                public class SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsActionDialAction : TeaModel {
                                    /// <summary>
                                    /// <para>The phone number used by the dial button. The number can contain only digits, plus signs (+), asterisks (*), and number signs (#). You can specify a short code supported by the service.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>+12025550124</para>
                                    /// </summary>
                                    [NameInMap("PhoneNumber")]
                                    [Validation(Required=false)]
                                    public string PhoneNumber { get; set; }

                                }

                                /// <summary>
                                /// <para>The fallback HTTPS URL that is opened when the terminal cannot perform the specified action. The URL can contain up to 2,048 characters. Do not include user credentials or control characters.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para><a href="https://example.com/appointments/APPT-001">https://example.com/appointments/APPT-001</a></para>
                                /// </summary>
                                [NameInMap("FallbackUrl")]
                                [Validation(Required=false)]
                                public string FallbackUrl { get; set; }

                                /// <summary>
                                /// <para>Opens the specified web page. Specify the Url parameter. You can use the Application parameter to specify how the URL is opened.</para>
                                /// </summary>
                                [NameInMap("OpenUrlAction")]
                                [Validation(Required=false)]
                                public SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsActionOpenUrlAction OpenUrlAction { get; set; }
                                public class SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsActionOpenUrlAction : TeaModel {
                                    /// <summary>
                                    /// <para>The method used to open the link. BROWSER indicates that a browser is used. WEBVIEW indicates that an in-app web page is used. If you select WEBVIEW, you must also specify WebviewViewMode.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>WEBVIEW</para>
                                    /// </summary>
                                    [NameInMap("Application")]
                                    [Validation(Required=false)]
                                    public string Application { get; set; }

                                    /// <summary>
                                    /// <para>The description of the in-app web page. You can specify this parameter only when Application is set to WEBVIEW. The description can contain up to 2,048 characters.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>Appointment details</para>
                                    /// </summary>
                                    [NameInMap("Description")]
                                    [Validation(Required=false)]
                                    public string Description { get; set; }

                                    /// <summary>
                                    /// <para>The HTTP or HTTPS URL that is opened after the user clicks the button. The URL can contain up to 2,048 characters. Do not include user credentials or control characters.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para><a href="https://example.com/appointments/APPT-001">https://example.com/appointments/APPT-001</a></para>
                                    /// </summary>
                                    [NameInMap("Url")]
                                    [Validation(Required=false)]
                                    public string Url { get; set; }

                                    /// <summary>
                                    /// <para>The display mode of the in-app web page. This parameter is required when Application is set to WEBVIEW. Valid values: FULL (full screen), HALF (half screen), and TALL (tall screen). Omit this parameter if a browser is used.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>HALF</para>
                                    /// </summary>
                                    [NameInMap("WebviewViewMode")]
                                    [Validation(Required=false)]
                                    public string WebviewViewMode { get; set; }

                                }

                                /// <summary>
                                /// <para>The business data returned when the user clicks the action button. Encode 1 to 1,536 bytes of data into a standard Base64 string. Retain the required equal signs at the end. The encoded string can contain up to 2,048 characters.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>dmlldw==</para>
                                /// </summary>
                                [NameInMap("PostbackData")]
                                [Validation(Required=false)]
                                public string PostbackData { get; set; }

                                /// <summary>
                                /// <para>Invites the user to share the current location. If you select this action, pass an empty object {}. The user decides whether to share the location.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>{}</para>
                                /// </summary>
                                [NameInMap("ShareLocationAction")]
                                [Validation(Required=false)]
                                public Dictionary<string, object> ShareLocationAction { get; set; }

                                /// <summary>
                                /// <para>The text displayed on the action button, such as view appointment. This parameter is required when you set an action. The text can contain up to 25 characters.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>View appointment</para>
                                /// </summary>
                                [NameInMap("Text")]
                                [Validation(Required=false)]
                                public string Text { get; set; }

                                /// <summary>
                                /// <para>Opens a map to view the specified location. Specify the latitude and longitude by using LatLong, or search for a place by using Query. You can specify only one of them.</para>
                                /// </summary>
                                [NameInMap("ViewLocationAction")]
                                [Validation(Required=false)]
                                public SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsActionViewLocationAction ViewLocationAction { get; set; }
                                public class SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsActionViewLocationAction : TeaModel {
                                    /// <summary>
                                    /// <para>The name of the place displayed on the map marker, such as the store name. The label can contain up to 2,048 characters.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>Sample store</para>
                                    /// </summary>
                                    [NameInMap("Label")]
                                    [Validation(Required=false)]
                                    public string Label { get; set; }

                                    /// <summary>
                                    /// <para>The latitude and longitude of the destination. Specify both Latitude and Longitude. If you use coordinates, omit the Query parameter.</para>
                                    /// </summary>
                                    [NameInMap("LatLong")]
                                    [Validation(Required=false)]
                                    public SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsActionViewLocationActionLatLong LatLong { get; set; }
                                    public class SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsActionViewLocationActionLatLong : TeaModel {
                                        /// <summary>
                                        /// <para>The latitude of the destination, in degrees. Valid values: -90 to 90. A positive value indicates north latitude, and a negative value indicates south latitude.</para>
                                        /// 
                                        /// <b>Example:</b>
                                        /// <para>1.2868</para>
                                        /// </summary>
                                        [NameInMap("Latitude")]
                                        [Validation(Required=false)]
                                        public double? Latitude { get; set; }

                                        /// <summary>
                                        /// <para>The longitude of the destination, in degrees. Valid values: -180 to 180. A positive value indicates east longitude, and a negative value indicates west longitude.</para>
                                        /// 
                                        /// <b>Example:</b>
                                        /// <para>103.8545</para>
                                        /// </summary>
                                        [NameInMap("Longitude")]
                                        [Validation(Required=false)]
                                        public double? Longitude { get; set; }

                                    }

                                    /// <summary>
                                    /// <para>The map search keyword, such as a place name or a detailed address. The keyword can contain up to 2,048 characters. This parameter and the LatLong parameter are mutually exclusive.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>Marina Bay, Singapore</para>
                                    /// </summary>
                                    [NameInMap("Query")]
                                    [Validation(Required=false)]
                                    public string Query { get; set; }

                                }

                            }

                            /// <summary>
                            /// <para>The suggested reply. This parameter and the Action parameter are mutually exclusive. Specify the Text parameter for the reply text that the user can select, and the PostbackData parameter used to identify the option.</para>
                            /// </summary>
                            [NameInMap("Reply")]
                            [Validation(Required=false)]
                            public SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsReply Reply { get; set; }
                            public class SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsReply : TeaModel {
                                /// <summary>
                                /// <para>The business data returned when the user selects the suggested reply. Encode 1 to 1,536 bytes of data into a standard Base64 string. Retain the required equal signs at the end. The encoded string can contain up to 2,048 characters.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>Y29uZmlybQ==</para>
                                /// </summary>
                                [NameInMap("PostbackData")]
                                [Validation(Required=false)]
                                public string PostbackData { get; set; }

                                /// <summary>
                                /// <para>The display text of the suggested reply, such as confirm store visit. This parameter is required when you set a suggested reply. The text can contain up to 25 characters.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>Confirm store visit</para>
                                /// </summary>
                                [NameInMap("Text")]
                                [Validation(Required=false)]
                                public string Text { get; set; }

                            }

                            /// <summary>
                            /// <para>Persistent display applies only to message-level suggestions for text messages. For in-card suggestions, omit this field and do not pass PERSISTENT.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>PERSISTENT</para>
                            /// </summary>
                            [NameInMap("SuggestionDisplay")]
                            [Validation(Required=false)]
                            public string SuggestionDisplay { get; set; }

                        }

                        /// <summary>
                        /// <para>The title of the card. Maximum of 200 characters. You must specify at least the title or media.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Appointment reminder</para>
                        /// </summary>
                        [NameInMap("Title")]
                        [Validation(Required=false)]
                        public string Title { get; set; }

                    }

                    /// <summary>
                    /// <para>The layout of the standalone card. HORIZONTAL indicates a horizontal layout. You must specify ThumbnailImageAlignment, and the card cannot contain only media. VERTICAL indicates a vertical layout. Omit ThumbnailImageAlignment.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>HORIZONTAL</para>
                    /// </summary>
                    [NameInMap("CardOrientation")]
                    [Validation(Required=false)]
                    public string CardOrientation { get; set; }

                    /// <summary>
                    /// <para>The thumbnail alignment for horizontal cards. LEFT indicates left-aligned, and RIGHT indicates right-aligned. This parameter is required only when CardOrientation is set to HORIZONTAL. Omit this parameter for vertical layouts.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>LEFT</para>
                    /// </summary>
                    [NameInMap("ThumbnailImageAlignment")]
                    [Validation(Required=false)]
                    public string ThumbnailImageAlignment { get; set; }

                }

            }

            /// <summary>
            /// <para>The list of message-level suggestions. A maximum of 11 suggestions are supported and displayed in the array order. For each item, select either a suggested reply or an action button.</para>
            /// </summary>
            [NameInMap("Suggestions")]
            [Validation(Required=false)]
            public List<SendRcsMessageRequestContentSuggestions> Suggestions { get; set; }
            public class SendRcsMessageRequestContentSuggestions : TeaModel {
                /// <summary>
                /// <para>The action button. This parameter and the Reply parameter are mutually exclusive. Specify the Text and PostbackData parameters, and then select an action from opening a URL, dialing a number, viewing a location, sharing a location, or creating a calendar event.</para>
                /// </summary>
                [NameInMap("Action")]
                [Validation(Required=false)]
                public SendRcsMessageRequestContentSuggestionsAction Action { get; set; }
                public class SendRcsMessageRequestContentSuggestionsAction : TeaModel {
                    /// <summary>
                    /// <para>Invites the user to create a calendar event. Specify the event title, start time, and end time. You can also add a description.</para>
                    /// </summary>
                    [NameInMap("CreateCalendarEventAction")]
                    [Validation(Required=false)]
                    public SendRcsMessageRequestContentSuggestionsActionCreateCalendarEventAction CreateCalendarEventAction { get; set; }
                    public class SendRcsMessageRequestContentSuggestionsActionCreateCalendarEventAction : TeaModel {
                        /// <summary>
                        /// <para>The supplementary description of the calendar event, such as notes for visiting the store. The description can contain up to 500 characters.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Please arrive at the store 10 minutes in advance</para>
                        /// </summary>
                        [NameInMap("Description")]
                        [Validation(Required=false)]
                        public string Description { get; set; }

                        /// <summary>
                        /// <para>The end time of the event. Specify the number of milliseconds that have elapsed since 00:00:00 UTC on January 1, 1970. The end time must be later than the start time.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1796094000000</para>
                        /// </summary>
                        [NameInMap("EndTime")]
                        [Validation(Required=false)]
                        public long? EndTime { get; set; }

                        /// <summary>
                        /// <para>The start time of the event. Specify the number of milliseconds that have elapsed since 00:00:00 UTC on January 1, 1970. Convert the time to a timestamp based on the time zone of the appointment location.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1796090400000</para>
                        /// </summary>
                        [NameInMap("StartTime")]
                        [Validation(Required=false)]
                        public long? StartTime { get; set; }

                        /// <summary>
                        /// <para>The title of the calendar event, such as store appointment. This parameter is required when you create a calendar event. The title can contain up to 100 characters.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Store appointment</para>
                        /// </summary>
                        [NameInMap("Title")]
                        [Validation(Required=false)]
                        public string Title { get; set; }

                    }

                    /// <summary>
                    /// <para>Opens the dialer interface. If you select this action, specify the target number in the PhoneNumber parameter.</para>
                    /// </summary>
                    [NameInMap("DialAction")]
                    [Validation(Required=false)]
                    public SendRcsMessageRequestContentSuggestionsActionDialAction DialAction { get; set; }
                    public class SendRcsMessageRequestContentSuggestionsActionDialAction : TeaModel {
                        /// <summary>
                        /// <para>The phone number used by the dial button. The number can contain only digits, plus signs (+), asterisks (*), and number signs (#). You can specify a short code supported by the service.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>+12025550124</para>
                        /// </summary>
                        [NameInMap("PhoneNumber")]
                        [Validation(Required=false)]
                        public string PhoneNumber { get; set; }

                    }

                    /// <summary>
                    /// <para>The fallback HTTPS URL that is opened when the terminal cannot perform the specified action. The URL can contain up to 2,048 characters. Do not include user credentials or control characters.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para><a href="https://example.com/appointments/APPT-001">https://example.com/appointments/APPT-001</a></para>
                    /// </summary>
                    [NameInMap("FallbackUrl")]
                    [Validation(Required=false)]
                    public string FallbackUrl { get; set; }

                    /// <summary>
                    /// <para>Opens the specified web page. Specify the Url parameter. You can use the Application parameter to specify how the URL is opened.</para>
                    /// </summary>
                    [NameInMap("OpenUrlAction")]
                    [Validation(Required=false)]
                    public SendRcsMessageRequestContentSuggestionsActionOpenUrlAction OpenUrlAction { get; set; }
                    public class SendRcsMessageRequestContentSuggestionsActionOpenUrlAction : TeaModel {
                        /// <summary>
                        /// <para>The method used to open the link. BROWSER indicates that a browser is used. WEBVIEW indicates that an in-app web page is used. If you select WEBVIEW, you must also specify WebviewViewMode.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>WEBVIEW</para>
                        /// </summary>
                        [NameInMap("Application")]
                        [Validation(Required=false)]
                        public string Application { get; set; }

                        /// <summary>
                        /// <para>The description of the in-app web page. You can specify this parameter only when Application is set to WEBVIEW. The description can contain up to 2,048 characters.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Appointment details</para>
                        /// </summary>
                        [NameInMap("Description")]
                        [Validation(Required=false)]
                        public string Description { get; set; }

                        /// <summary>
                        /// <para>The HTTP or HTTPS URL that is opened after the user clicks the button. The URL can contain up to 2,048 characters. Do not include user credentials or control characters.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para><a href="https://example.com/appointments/APPT-001">https://example.com/appointments/APPT-001</a></para>
                        /// </summary>
                        [NameInMap("Url")]
                        [Validation(Required=false)]
                        public string Url { get; set; }

                        /// <summary>
                        /// <para>The display mode of the in-app web page. This parameter is required when Application is set to WEBVIEW. Valid values: FULL (full screen), HALF (half screen), and TALL (tall screen). Omit this parameter if a browser is used.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>HALF</para>
                        /// </summary>
                        [NameInMap("WebviewViewMode")]
                        [Validation(Required=false)]
                        public string WebviewViewMode { get; set; }

                    }

                    /// <summary>
                    /// <para>The business data returned when the user clicks the action button. Encode 1 to 1,536 bytes of data into a standard Base64 string. Retain the required equal signs at the end. The encoded string can contain up to 2,048 characters.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>dmlldw==</para>
                    /// </summary>
                    [NameInMap("PostbackData")]
                    [Validation(Required=false)]
                    public string PostbackData { get; set; }

                    /// <summary>
                    /// <para>Invites the user to share the current location. If you select this action, pass an empty object {}. The user decides whether to share the location.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{}</para>
                    /// </summary>
                    [NameInMap("ShareLocationAction")]
                    [Validation(Required=false)]
                    public Dictionary<string, object> ShareLocationAction { get; set; }

                    /// <summary>
                    /// <para>The text displayed on the action button, such as view appointment. This parameter is required when you set an action. The text can contain up to 25 characters.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>View appointment</para>
                    /// </summary>
                    [NameInMap("Text")]
                    [Validation(Required=false)]
                    public string Text { get; set; }

                    /// <summary>
                    /// <para>Opens a map to view the specified location. Specify the latitude and longitude by using LatLong, or search for a place by using Query. You can specify only one of them.</para>
                    /// </summary>
                    [NameInMap("ViewLocationAction")]
                    [Validation(Required=false)]
                    public SendRcsMessageRequestContentSuggestionsActionViewLocationAction ViewLocationAction { get; set; }
                    public class SendRcsMessageRequestContentSuggestionsActionViewLocationAction : TeaModel {
                        /// <summary>
                        /// <para>The name of the place displayed on the map marker, such as the store name. The label can contain up to 2,048 characters.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Sample store</para>
                        /// </summary>
                        [NameInMap("Label")]
                        [Validation(Required=false)]
                        public string Label { get; set; }

                        /// <summary>
                        /// <para>The latitude and longitude of the destination. Specify both Latitude and Longitude. If you use coordinates, omit the Query parameter.</para>
                        /// </summary>
                        [NameInMap("LatLong")]
                        [Validation(Required=false)]
                        public SendRcsMessageRequestContentSuggestionsActionViewLocationActionLatLong LatLong { get; set; }
                        public class SendRcsMessageRequestContentSuggestionsActionViewLocationActionLatLong : TeaModel {
                            /// <summary>
                            /// <para>The latitude of the destination, in degrees. Valid values: -90 to 90. A positive value indicates north latitude, and a negative value indicates south latitude.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1.2868</para>
                            /// </summary>
                            [NameInMap("Latitude")]
                            [Validation(Required=false)]
                            public double? Latitude { get; set; }

                            /// <summary>
                            /// <para>The longitude of the destination, in degrees. Valid values: -180 to 180. A positive value indicates east longitude, and a negative value indicates west longitude.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>103.8545</para>
                            /// </summary>
                            [NameInMap("Longitude")]
                            [Validation(Required=false)]
                            public double? Longitude { get; set; }

                        }

                        /// <summary>
                        /// <para>The map search keyword, such as a place name or a detailed address. The keyword can contain up to 2,048 characters. This parameter and the LatLong parameter are mutually exclusive.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Marina Bay, Singapore</para>
                        /// </summary>
                        [NameInMap("Query")]
                        [Validation(Required=false)]
                        public string Query { get; set; }

                    }

                }

                /// <summary>
                /// <para>The suggested reply. This parameter and the Action parameter are mutually exclusive. Specify the Text parameter for the reply text that the user can select, and the PostbackData parameter used to identify the option.</para>
                /// </summary>
                [NameInMap("Reply")]
                [Validation(Required=false)]
                public SendRcsMessageRequestContentSuggestionsReply Reply { get; set; }
                public class SendRcsMessageRequestContentSuggestionsReply : TeaModel {
                    /// <summary>
                    /// <para>The business data returned when the user selects the suggested reply. Encode 1 to 1,536 bytes of data into a standard Base64 string. Retain the required equal signs at the end. The encoded string can contain up to 2,048 characters.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Y29uZmlybQ==</para>
                    /// </summary>
                    [NameInMap("PostbackData")]
                    [Validation(Required=false)]
                    public string PostbackData { get; set; }

                    /// <summary>
                    /// <para>The display text of the suggested reply, such as confirm store visit. This parameter is required when you set a suggested reply. The text can contain up to 25 characters.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Confirm store visit</para>
                    /// </summary>
                    [NameInMap("Text")]
                    [Validation(Required=false)]
                    public string Text { get; set; }

                }

                /// <summary>
                /// <para>The display mode of the suggestion. You can set this parameter to PERSISTENT only for message-level suggestions of TEXT messages, which indicates that the suggestions are persistently displayed. A maximum of four persistent suggestions can be set. Omit this parameter in other cases.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PERSISTENT</para>
                /// </summary>
                [NameInMap("SuggestionDisplay")]
                [Validation(Required=false)]
                public string SuggestionDisplay { get; set; }

            }

            /// <summary>
            /// <para>The body of the text message. This parameter is required when Type is set to TEXT. The body can contain up to 3,072 characters and cannot consist entirely of whitespace characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Your appointment is scheduled for 10:00 AM tomorrow. Please confirm whether you will visit the store</para>
            /// </summary>
            [NameInMap("Text")]
            [Validation(Required=false)]
            public string Text { get; set; }

            /// <summary>
            /// <para>The message type. This parameter is required and case-sensitive. TEXT indicates a text message. Specify the Text parameter. MEDIA indicates a standalone media message. Specify the Media parameter. CARD indicates a standalone card. Specify the RichCard.StandaloneCard parameter. CAROUSEL indicates a carousel card. Specify the RichCard.CarouselCard parameter. Specify only the content that corresponds to the message type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TEXT</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The custom business string, such as an order ID or transaction ID, up to 256 Unicode code points. The downstream status receipt returns this value as-is in the root-level extra field. Do not use it to deduplicate send requests.</para>
        /// 
        /// <b>Example:</b>
        /// <para>APPT-001</para>
        /// </summary>
        [NameInMap("Extra")]
        [Validation(Required=false)]
        public string Extra { get; set; }

        /// <summary>
        /// <para>The international mobile phone number of the recipient. Specify the country or region code and the mobile phone number. The number must contain 2 to 15 digits, cannot start with 0, and can be prefixed with a plus sign (+). Do not include spaces, hyphens, parentheses, or the 00 prefix. Mobile phone numbers in the Chinese mainland (+86) are not supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>+12025550123</para>
        /// </summary>
        [NameInMap("Recipient")]
        [Validation(Required=false)]
        public string Recipient { get; set; }

    }

}
