// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20180501.Models
{
    public class SendRcsMessageRequest : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>demo-agent</para>
        /// </summary>
        [NameInMap("AgentId")]
        [Validation(Required=false)]
        public string AgentId { get; set; }

        [NameInMap("Content")]
        [Validation(Required=false)]
        public SendRcsMessageRequestContent Content { get; set; }
        public class SendRcsMessageRequestContent : TeaModel {
            [NameInMap("Media")]
            [Validation(Required=false)]
            public SendRcsMessageRequestContentMedia Media { get; set; }
            public class SendRcsMessageRequestContentMedia : TeaModel {
                [NameInMap("ContentInfo")]
                [Validation(Required=false)]
                public SendRcsMessageRequestContentMediaContentInfo ContentInfo { get; set; }
                public class SendRcsMessageRequestContentMediaContentInfo : TeaModel {
                    /// <summary>
                    /// <b>Example:</b>
                    /// <para><a href="https://example.com/media/appointment.jpg">https://example.com/media/appointment.jpg</a></para>
                    /// </summary>
                    [NameInMap("FileUrl")]
                    [Validation(Required=false)]
                    public string FileUrl { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para><a href="https://example.com/media/appointment-thumb.jpg">https://example.com/media/appointment-thumb.jpg</a></para>
                    /// </summary>
                    [NameInMap("ThumbnailUrl")]
                    [Validation(Required=false)]
                    public string ThumbnailUrl { get; set; }

                }

                [NameInMap("Height")]
                [Validation(Required=false)]
                public string Height { get; set; }

            }

            [NameInMap("RichCard")]
            [Validation(Required=false)]
            public SendRcsMessageRequestContentRichCard RichCard { get; set; }
            public class SendRcsMessageRequestContentRichCard : TeaModel {
                [NameInMap("CarouselCard")]
                [Validation(Required=false)]
                public SendRcsMessageRequestContentRichCardCarouselCard CarouselCard { get; set; }
                public class SendRcsMessageRequestContentRichCardCarouselCard : TeaModel {
                    [NameInMap("CardContents")]
                    [Validation(Required=false)]
                    public List<SendRcsMessageRequestContentRichCardCarouselCardCardContents> CardContents { get; set; }
                    public class SendRcsMessageRequestContentRichCardCarouselCardCardContents : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>请提前十分钟到店。</para>
                        /// </summary>
                        [NameInMap("Description")]
                        [Validation(Required=false)]
                        public string Description { get; set; }

                        [NameInMap("Media")]
                        [Validation(Required=false)]
                        public SendRcsMessageRequestContentRichCardCarouselCardCardContentsMedia Media { get; set; }
                        public class SendRcsMessageRequestContentRichCardCarouselCardCardContentsMedia : TeaModel {
                            [NameInMap("ContentInfo")]
                            [Validation(Required=false)]
                            public SendRcsMessageRequestContentRichCardCarouselCardCardContentsMediaContentInfo ContentInfo { get; set; }
                            public class SendRcsMessageRequestContentRichCardCarouselCardCardContentsMediaContentInfo : TeaModel {
                                /// <summary>
                                /// <b>Example:</b>
                                /// <para><a href="https://example.com/media/appointment.jpg">https://example.com/media/appointment.jpg</a></para>
                                /// </summary>
                                [NameInMap("FileUrl")]
                                [Validation(Required=false)]
                                public string FileUrl { get; set; }

                                /// <summary>
                                /// <b>Example:</b>
                                /// <para><a href="https://example.com/media/appointment-thumb.jpg">https://example.com/media/appointment-thumb.jpg</a></para>
                                /// </summary>
                                [NameInMap("ThumbnailUrl")]
                                [Validation(Required=false)]
                                public string ThumbnailUrl { get; set; }

                            }

                            /// <summary>
                            /// <b>Example:</b>
                            /// <para>MEDIUM</para>
                            /// </summary>
                            [NameInMap("Height")]
                            [Validation(Required=false)]
                            public string Height { get; set; }

                        }

                        [NameInMap("Suggestions")]
                        [Validation(Required=false)]
                        public List<SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestions> Suggestions { get; set; }
                        public class SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestions : TeaModel {
                            [NameInMap("Action")]
                            [Validation(Required=false)]
                            public SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsAction Action { get; set; }
                            public class SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsAction : TeaModel {
                                [NameInMap("CreateCalendarEventAction")]
                                [Validation(Required=false)]
                                public SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsActionCreateCalendarEventAction CreateCalendarEventAction { get; set; }
                                public class SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsActionCreateCalendarEventAction : TeaModel {
                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para>请提前十分钟到店。</para>
                                    /// </summary>
                                    [NameInMap("Description")]
                                    [Validation(Required=false)]
                                    public string Description { get; set; }

                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para>1796094000000</para>
                                    /// </summary>
                                    [NameInMap("EndTime")]
                                    [Validation(Required=false)]
                                    public long? EndTime { get; set; }

                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para>1796090400000</para>
                                    /// </summary>
                                    [NameInMap("StartTime")]
                                    [Validation(Required=false)]
                                    public long? StartTime { get; set; }

                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para>到店预约</para>
                                    /// </summary>
                                    [NameInMap("Title")]
                                    [Validation(Required=false)]
                                    public string Title { get; set; }

                                }

                                [NameInMap("DialAction")]
                                [Validation(Required=false)]
                                public SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsActionDialAction DialAction { get; set; }
                                public class SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsActionDialAction : TeaModel {
                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para>+12025550124</para>
                                    /// </summary>
                                    [NameInMap("PhoneNumber")]
                                    [Validation(Required=false)]
                                    public string PhoneNumber { get; set; }

                                }

                                /// <summary>
                                /// <b>Example:</b>
                                /// <para><a href="https://example.com/appointments/APPT-001">https://example.com/appointments/APPT-001</a></para>
                                /// </summary>
                                [NameInMap("FallbackUrl")]
                                [Validation(Required=false)]
                                public string FallbackUrl { get; set; }

                                [NameInMap("OpenUrlAction")]
                                [Validation(Required=false)]
                                public SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsActionOpenUrlAction OpenUrlAction { get; set; }
                                public class SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsActionOpenUrlAction : TeaModel {
                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para>WEBVIEW</para>
                                    /// </summary>
                                    [NameInMap("Application")]
                                    [Validation(Required=false)]
                                    public string Application { get; set; }

                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para>预约详情</para>
                                    /// </summary>
                                    [NameInMap("Description")]
                                    [Validation(Required=false)]
                                    public string Description { get; set; }

                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para><a href="https://example.com/appointments/APPT-001">https://example.com/appointments/APPT-001</a></para>
                                    /// </summary>
                                    [NameInMap("Url")]
                                    [Validation(Required=false)]
                                    public string Url { get; set; }

                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para>HALF</para>
                                    /// </summary>
                                    [NameInMap("WebviewViewMode")]
                                    [Validation(Required=false)]
                                    public string WebviewViewMode { get; set; }

                                }

                                /// <summary>
                                /// <b>Example:</b>
                                /// <para>dmlldw==</para>
                                /// </summary>
                                [NameInMap("PostbackData")]
                                [Validation(Required=false)]
                                public string PostbackData { get; set; }

                                [NameInMap("ShareLocationAction")]
                                [Validation(Required=false)]
                                public Dictionary<string, object> ShareLocationAction { get; set; }

                                /// <summary>
                                /// <b>Example:</b>
                                /// <para>查看预约</para>
                                /// </summary>
                                [NameInMap("Text")]
                                [Validation(Required=false)]
                                public string Text { get; set; }

                                [NameInMap("ViewLocationAction")]
                                [Validation(Required=false)]
                                public SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsActionViewLocationAction ViewLocationAction { get; set; }
                                public class SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsActionViewLocationAction : TeaModel {
                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para>示例门店</para>
                                    /// </summary>
                                    [NameInMap("Label")]
                                    [Validation(Required=false)]
                                    public string Label { get; set; }

                                    [NameInMap("LatLong")]
                                    [Validation(Required=false)]
                                    public SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsActionViewLocationActionLatLong LatLong { get; set; }
                                    public class SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsActionViewLocationActionLatLong : TeaModel {
                                        /// <summary>
                                        /// <b>Example:</b>
                                        /// <para>1.2868</para>
                                        /// </summary>
                                        [NameInMap("Latitude")]
                                        [Validation(Required=false)]
                                        public double? Latitude { get; set; }

                                        /// <summary>
                                        /// <b>Example:</b>
                                        /// <para>103.8545</para>
                                        /// </summary>
                                        [NameInMap("Longitude")]
                                        [Validation(Required=false)]
                                        public double? Longitude { get; set; }

                                    }

                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para>Marina Bay, Singapore</para>
                                    /// </summary>
                                    [NameInMap("Query")]
                                    [Validation(Required=false)]
                                    public string Query { get; set; }

                                }

                            }

                            [NameInMap("Reply")]
                            [Validation(Required=false)]
                            public SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsReply Reply { get; set; }
                            public class SendRcsMessageRequestContentRichCardCarouselCardCardContentsSuggestionsReply : TeaModel {
                                /// <summary>
                                /// <b>Example:</b>
                                /// <para>Y29uZmlybQ==</para>
                                /// </summary>
                                [NameInMap("PostbackData")]
                                [Validation(Required=false)]
                                public string PostbackData { get; set; }

                                /// <summary>
                                /// <b>Example:</b>
                                /// <para>确认到店</para>
                                /// </summary>
                                [NameInMap("Text")]
                                [Validation(Required=false)]
                                public string Text { get; set; }

                            }

                            [NameInMap("SuggestionDisplay")]
                            [Validation(Required=false)]
                            public string SuggestionDisplay { get; set; }

                        }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>预约提醒</para>
                        /// </summary>
                        [NameInMap("Title")]
                        [Validation(Required=false)]
                        public string Title { get; set; }

                    }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>MEDIUM</para>
                    /// </summary>
                    [NameInMap("CardWidth")]
                    [Validation(Required=false)]
                    public string CardWidth { get; set; }

                }

                [NameInMap("StandaloneCard")]
                [Validation(Required=false)]
                public SendRcsMessageRequestContentRichCardStandaloneCard StandaloneCard { get; set; }
                public class SendRcsMessageRequestContentRichCardStandaloneCard : TeaModel {
                    [NameInMap("CardContent")]
                    [Validation(Required=false)]
                    public SendRcsMessageRequestContentRichCardStandaloneCardCardContent CardContent { get; set; }
                    public class SendRcsMessageRequestContentRichCardStandaloneCardCardContent : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>请提前十分钟到店。</para>
                        /// </summary>
                        [NameInMap("Description")]
                        [Validation(Required=false)]
                        public string Description { get; set; }

                        [NameInMap("Media")]
                        [Validation(Required=false)]
                        public SendRcsMessageRequestContentRichCardStandaloneCardCardContentMedia Media { get; set; }
                        public class SendRcsMessageRequestContentRichCardStandaloneCardCardContentMedia : TeaModel {
                            [NameInMap("ContentInfo")]
                            [Validation(Required=false)]
                            public SendRcsMessageRequestContentRichCardStandaloneCardCardContentMediaContentInfo ContentInfo { get; set; }
                            public class SendRcsMessageRequestContentRichCardStandaloneCardCardContentMediaContentInfo : TeaModel {
                                /// <summary>
                                /// <b>Example:</b>
                                /// <para><a href="https://example.com/media/appointment.jpg">https://example.com/media/appointment.jpg</a></para>
                                /// </summary>
                                [NameInMap("FileUrl")]
                                [Validation(Required=false)]
                                public string FileUrl { get; set; }

                                /// <summary>
                                /// <b>Example:</b>
                                /// <para><a href="https://example.com/media/appointment-thumb.jpg">https://example.com/media/appointment-thumb.jpg</a></para>
                                /// </summary>
                                [NameInMap("ThumbnailUrl")]
                                [Validation(Required=false)]
                                public string ThumbnailUrl { get; set; }

                            }

                            /// <summary>
                            /// <b>Example:</b>
                            /// <para>MEDIUM</para>
                            /// </summary>
                            [NameInMap("Height")]
                            [Validation(Required=false)]
                            public string Height { get; set; }

                        }

                        [NameInMap("Suggestions")]
                        [Validation(Required=false)]
                        public List<SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestions> Suggestions { get; set; }
                        public class SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestions : TeaModel {
                            [NameInMap("Action")]
                            [Validation(Required=false)]
                            public SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsAction Action { get; set; }
                            public class SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsAction : TeaModel {
                                [NameInMap("CreateCalendarEventAction")]
                                [Validation(Required=false)]
                                public SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsActionCreateCalendarEventAction CreateCalendarEventAction { get; set; }
                                public class SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsActionCreateCalendarEventAction : TeaModel {
                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para>请提前十分钟到店。</para>
                                    /// </summary>
                                    [NameInMap("Description")]
                                    [Validation(Required=false)]
                                    public string Description { get; set; }

                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para>1796094000000</para>
                                    /// </summary>
                                    [NameInMap("EndTime")]
                                    [Validation(Required=false)]
                                    public long? EndTime { get; set; }

                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para>1796090400000</para>
                                    /// </summary>
                                    [NameInMap("StartTime")]
                                    [Validation(Required=false)]
                                    public long? StartTime { get; set; }

                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para>到店预约</para>
                                    /// </summary>
                                    [NameInMap("Title")]
                                    [Validation(Required=false)]
                                    public string Title { get; set; }

                                }

                                [NameInMap("DialAction")]
                                [Validation(Required=false)]
                                public SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsActionDialAction DialAction { get; set; }
                                public class SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsActionDialAction : TeaModel {
                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para>+12025550124</para>
                                    /// </summary>
                                    [NameInMap("PhoneNumber")]
                                    [Validation(Required=false)]
                                    public string PhoneNumber { get; set; }

                                }

                                /// <summary>
                                /// <b>Example:</b>
                                /// <para><a href="https://example.com/appointments/APPT-001">https://example.com/appointments/APPT-001</a></para>
                                /// </summary>
                                [NameInMap("FallbackUrl")]
                                [Validation(Required=false)]
                                public string FallbackUrl { get; set; }

                                [NameInMap("OpenUrlAction")]
                                [Validation(Required=false)]
                                public SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsActionOpenUrlAction OpenUrlAction { get; set; }
                                public class SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsActionOpenUrlAction : TeaModel {
                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para>WEBVIEW</para>
                                    /// </summary>
                                    [NameInMap("Application")]
                                    [Validation(Required=false)]
                                    public string Application { get; set; }

                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para>预约详情</para>
                                    /// </summary>
                                    [NameInMap("Description")]
                                    [Validation(Required=false)]
                                    public string Description { get; set; }

                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para><a href="https://example.com/appointments/APPT-001">https://example.com/appointments/APPT-001</a></para>
                                    /// </summary>
                                    [NameInMap("Url")]
                                    [Validation(Required=false)]
                                    public string Url { get; set; }

                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para>HALF</para>
                                    /// </summary>
                                    [NameInMap("WebviewViewMode")]
                                    [Validation(Required=false)]
                                    public string WebviewViewMode { get; set; }

                                }

                                /// <summary>
                                /// <b>Example:</b>
                                /// <para>dmlldw==</para>
                                /// </summary>
                                [NameInMap("PostbackData")]
                                [Validation(Required=false)]
                                public string PostbackData { get; set; }

                                [NameInMap("ShareLocationAction")]
                                [Validation(Required=false)]
                                public Dictionary<string, object> ShareLocationAction { get; set; }

                                /// <summary>
                                /// <b>Example:</b>
                                /// <para>查看预约</para>
                                /// </summary>
                                [NameInMap("Text")]
                                [Validation(Required=false)]
                                public string Text { get; set; }

                                [NameInMap("ViewLocationAction")]
                                [Validation(Required=false)]
                                public SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsActionViewLocationAction ViewLocationAction { get; set; }
                                public class SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsActionViewLocationAction : TeaModel {
                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para>示例门店</para>
                                    /// </summary>
                                    [NameInMap("Label")]
                                    [Validation(Required=false)]
                                    public string Label { get; set; }

                                    [NameInMap("LatLong")]
                                    [Validation(Required=false)]
                                    public SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsActionViewLocationActionLatLong LatLong { get; set; }
                                    public class SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsActionViewLocationActionLatLong : TeaModel {
                                        /// <summary>
                                        /// <b>Example:</b>
                                        /// <para>1.2868</para>
                                        /// </summary>
                                        [NameInMap("Latitude")]
                                        [Validation(Required=false)]
                                        public double? Latitude { get; set; }

                                        /// <summary>
                                        /// <b>Example:</b>
                                        /// <para>103.8545</para>
                                        /// </summary>
                                        [NameInMap("Longitude")]
                                        [Validation(Required=false)]
                                        public double? Longitude { get; set; }

                                    }

                                    /// <summary>
                                    /// <b>Example:</b>
                                    /// <para>Marina Bay, Singapore</para>
                                    /// </summary>
                                    [NameInMap("Query")]
                                    [Validation(Required=false)]
                                    public string Query { get; set; }

                                }

                            }

                            [NameInMap("Reply")]
                            [Validation(Required=false)]
                            public SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsReply Reply { get; set; }
                            public class SendRcsMessageRequestContentRichCardStandaloneCardCardContentSuggestionsReply : TeaModel {
                                /// <summary>
                                /// <b>Example:</b>
                                /// <para>Y29uZmlybQ==</para>
                                /// </summary>
                                [NameInMap("PostbackData")]
                                [Validation(Required=false)]
                                public string PostbackData { get; set; }

                                /// <summary>
                                /// <b>Example:</b>
                                /// <para>确认到店</para>
                                /// </summary>
                                [NameInMap("Text")]
                                [Validation(Required=false)]
                                public string Text { get; set; }

                            }

                            [NameInMap("SuggestionDisplay")]
                            [Validation(Required=false)]
                            public string SuggestionDisplay { get; set; }

                        }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>预约提醒</para>
                        /// </summary>
                        [NameInMap("Title")]
                        [Validation(Required=false)]
                        public string Title { get; set; }

                    }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>HORIZONTAL</para>
                    /// </summary>
                    [NameInMap("CardOrientation")]
                    [Validation(Required=false)]
                    public string CardOrientation { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>LEFT</para>
                    /// </summary>
                    [NameInMap("ThumbnailImageAlignment")]
                    [Validation(Required=false)]
                    public string ThumbnailImageAlignment { get; set; }

                }

            }

            [NameInMap("Suggestions")]
            [Validation(Required=false)]
            public List<SendRcsMessageRequestContentSuggestions> Suggestions { get; set; }
            public class SendRcsMessageRequestContentSuggestions : TeaModel {
                [NameInMap("Action")]
                [Validation(Required=false)]
                public SendRcsMessageRequestContentSuggestionsAction Action { get; set; }
                public class SendRcsMessageRequestContentSuggestionsAction : TeaModel {
                    [NameInMap("CreateCalendarEventAction")]
                    [Validation(Required=false)]
                    public SendRcsMessageRequestContentSuggestionsActionCreateCalendarEventAction CreateCalendarEventAction { get; set; }
                    public class SendRcsMessageRequestContentSuggestionsActionCreateCalendarEventAction : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>请提前十分钟到店。</para>
                        /// </summary>
                        [NameInMap("Description")]
                        [Validation(Required=false)]
                        public string Description { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>1796094000000</para>
                        /// </summary>
                        [NameInMap("EndTime")]
                        [Validation(Required=false)]
                        public long? EndTime { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>1796090400000</para>
                        /// </summary>
                        [NameInMap("StartTime")]
                        [Validation(Required=false)]
                        public long? StartTime { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>到店预约</para>
                        /// </summary>
                        [NameInMap("Title")]
                        [Validation(Required=false)]
                        public string Title { get; set; }

                    }

                    [NameInMap("DialAction")]
                    [Validation(Required=false)]
                    public SendRcsMessageRequestContentSuggestionsActionDialAction DialAction { get; set; }
                    public class SendRcsMessageRequestContentSuggestionsActionDialAction : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>+12025550124</para>
                        /// </summary>
                        [NameInMap("PhoneNumber")]
                        [Validation(Required=false)]
                        public string PhoneNumber { get; set; }

                    }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para><a href="https://example.com/appointments/APPT-001">https://example.com/appointments/APPT-001</a></para>
                    /// </summary>
                    [NameInMap("FallbackUrl")]
                    [Validation(Required=false)]
                    public string FallbackUrl { get; set; }

                    [NameInMap("OpenUrlAction")]
                    [Validation(Required=false)]
                    public SendRcsMessageRequestContentSuggestionsActionOpenUrlAction OpenUrlAction { get; set; }
                    public class SendRcsMessageRequestContentSuggestionsActionOpenUrlAction : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>WEBVIEW</para>
                        /// </summary>
                        [NameInMap("Application")]
                        [Validation(Required=false)]
                        public string Application { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>预约详情</para>
                        /// </summary>
                        [NameInMap("Description")]
                        [Validation(Required=false)]
                        public string Description { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para><a href="https://example.com/appointments/APPT-001">https://example.com/appointments/APPT-001</a></para>
                        /// </summary>
                        [NameInMap("Url")]
                        [Validation(Required=false)]
                        public string Url { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>HALF</para>
                        /// </summary>
                        [NameInMap("WebviewViewMode")]
                        [Validation(Required=false)]
                        public string WebviewViewMode { get; set; }

                    }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>dmlldw==</para>
                    /// </summary>
                    [NameInMap("PostbackData")]
                    [Validation(Required=false)]
                    public string PostbackData { get; set; }

                    [NameInMap("ShareLocationAction")]
                    [Validation(Required=false)]
                    public Dictionary<string, object> ShareLocationAction { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>查看预约</para>
                    /// </summary>
                    [NameInMap("Text")]
                    [Validation(Required=false)]
                    public string Text { get; set; }

                    [NameInMap("ViewLocationAction")]
                    [Validation(Required=false)]
                    public SendRcsMessageRequestContentSuggestionsActionViewLocationAction ViewLocationAction { get; set; }
                    public class SendRcsMessageRequestContentSuggestionsActionViewLocationAction : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>示例门店</para>
                        /// </summary>
                        [NameInMap("Label")]
                        [Validation(Required=false)]
                        public string Label { get; set; }

                        [NameInMap("LatLong")]
                        [Validation(Required=false)]
                        public SendRcsMessageRequestContentSuggestionsActionViewLocationActionLatLong LatLong { get; set; }
                        public class SendRcsMessageRequestContentSuggestionsActionViewLocationActionLatLong : TeaModel {
                            /// <summary>
                            /// <b>Example:</b>
                            /// <para>1.2868</para>
                            /// </summary>
                            [NameInMap("Latitude")]
                            [Validation(Required=false)]
                            public double? Latitude { get; set; }

                            /// <summary>
                            /// <b>Example:</b>
                            /// <para>103.8545</para>
                            /// </summary>
                            [NameInMap("Longitude")]
                            [Validation(Required=false)]
                            public double? Longitude { get; set; }

                        }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>Marina Bay, Singapore</para>
                        /// </summary>
                        [NameInMap("Query")]
                        [Validation(Required=false)]
                        public string Query { get; set; }

                    }

                }

                [NameInMap("Reply")]
                [Validation(Required=false)]
                public SendRcsMessageRequestContentSuggestionsReply Reply { get; set; }
                public class SendRcsMessageRequestContentSuggestionsReply : TeaModel {
                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>Y29uZmlybQ==</para>
                    /// </summary>
                    [NameInMap("PostbackData")]
                    [Validation(Required=false)]
                    public string PostbackData { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>确认到店</para>
                    /// </summary>
                    [NameInMap("Text")]
                    [Validation(Required=false)]
                    public string Text { get; set; }

                }

                /// <summary>
                /// <b>Example:</b>
                /// <para>PERSISTENT</para>
                /// </summary>
                [NameInMap("SuggestionDisplay")]
                [Validation(Required=false)]
                public string SuggestionDisplay { get; set; }

            }

            /// <summary>
            /// <b>Example:</b>
            /// <para>您的预约时间为明天上午10点，请确认是否到店。</para>
            /// </summary>
            [NameInMap("Text")]
            [Validation(Required=false)]
            public string Text { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>TEXT</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>APPT-001</para>
        /// </summary>
        [NameInMap("Extra")]
        [Validation(Required=false)]
        public string Extra { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>+12025550123</para>
        /// </summary>
        [NameInMap("Recipient")]
        [Validation(Required=false)]
        public string Recipient { get; set; }

    }

}
