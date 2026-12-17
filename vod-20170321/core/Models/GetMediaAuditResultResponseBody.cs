// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Vod20170321.Models
{
    public class GetMediaAuditResultResponseBody : TeaModel {
        /// <summary>
        /// <para>The content moderation result.</para>
        /// </summary>
        [NameInMap("MediaAuditResult")]
        [Validation(Required=false)]
        public GetMediaAuditResultResponseBodyMediaAuditResult MediaAuditResult { get; set; }
        public class GetMediaAuditResultResponseBodyMediaAuditResult : TeaModel {
            /// <summary>
            /// <para>The moderated content that contains violations. Multiple values are separated by commas (,). Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>video</b>: video.</description></item>
            /// <item><description><b>image-cover</b>: thumbnail.</description></item>
            /// <item><description><b>text-title</b>: title.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>video</para>
            /// </summary>
            [NameInMap("AbnormalModules")]
            [Validation(Required=false)]
            public string AbnormalModules { get; set; }

            /// <summary>
            /// <para>The audio moderation result.</para>
            /// </summary>
            [NameInMap("AudioResult")]
            [Validation(Required=false)]
            public List<GetMediaAuditResultResponseBodyMediaAuditResultAudioResult> AudioResult { get; set; }
            public class GetMediaAuditResultResponseBodyMediaAuditResultAudioResult : TeaModel {
                /// <summary>
                /// <para>The category of the moderation result. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>normal</b>: normal.</description></item>
                /// <item><description><b>spam</b>: spam.</description></item>
                /// <item><description><b>ad</b>: ads.</description></item>
                /// <item><description><b>politics</b>: political content.</description></item>
                /// <item><description><b>terrorism</b>: terrorism.</description></item>
                /// <item><description><b>abuse</b>: abuse.</description></item>
                /// <item><description><b>porn</b>: pornography.</description></item>
                /// <item><description><b>flood</b>: flooding.</description></item>
                /// <item><description><b>contraband</b>: contraband.</description></item>
                /// <item><description><b>meaningless</b>: meaningless.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>normal</para>
                /// </summary>
                [NameInMap("Label")]
                [Validation(Required=false)]
                public string Label { get; set; }

                /// <summary>
                /// <para>The moderation scene. Fixed value: <b>antispam</b>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>antispam</para>
                /// </summary>
                [NameInMap("Scene")]
                [Validation(Required=false)]
                public string Scene { get; set; }

                /// <summary>
                /// <para>The score of the audio that hits the label. Valid values: <c>[0, 100]</c>. The score indicates the probability that the audio belongs to the corresponding label category. A higher score indicates higher accuracy.</para>
                /// 
                /// <b>Example:</b>
                /// <para>99.91</para>
                /// </summary>
                [NameInMap("Score")]
                [Validation(Required=false)]
                public string Score { get; set; }

                /// <summary>
                /// <para>The suggestion for the content moderation result. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>block</b>: violation.</description></item>
                /// <item><description><b>review</b>: suspected.</description></item>
                /// <item><description><b>pass</b>: passed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>pass</para>
                /// </summary>
                [NameInMap("Suggestion")]
                [Validation(Required=false)]
                public string Suggestion { get; set; }

            }

            /// <summary>
            /// <para>The image moderation result.</para>
            /// </summary>
            [NameInMap("ImageResult")]
            [Validation(Required=false)]
            public List<GetMediaAuditResultResponseBodyMediaAuditResultImageResult> ImageResult { get; set; }
            public class GetMediaAuditResultResponseBodyMediaAuditResultImageResult : TeaModel {
                /// <summary>
                /// <para>The category of the image moderation result. Multiple values are separated by commas (,). Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>porn</b>: pornographic content.</description></item>
                /// <item><description><b>terrorism</b>: terrorism and political content.</description></item>
                /// <item><description><b>ad</b>: image and text violations.</description></item>
                /// <item><description><b>live</b>: undesirable scenes.</description></item>
                /// <item><description><b>logo</b>: image logos.</description></item>
                /// <item><description><b>normal</b>: normal.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>porn</para>
                /// </summary>
                [NameInMap("Label")]
                [Validation(Required=false)]
                public string Label { get; set; }

                /// <summary>
                /// <para>The details of the image moderation result.</para>
                /// </summary>
                [NameInMap("Result")]
                [Validation(Required=false)]
                public List<GetMediaAuditResultResponseBodyMediaAuditResultImageResultResult> Result { get; set; }
                public class GetMediaAuditResultResponseBodyMediaAuditResultImageResultResult : TeaModel {
                    /// <summary>
                    /// <para>The category of the moderation result.</para>
                    /// <para>If the scene is <b>porn</b>, valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>porn</b>: pornography.</description></item>
                    /// <item><description><b>sexy</b>: sexy.</description></item>
                    /// <item><description><b>normal</b>: normal.</description></item>
                    /// </list>
                    /// <para>If the scene is <b>terrorism</b>, valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>normal</b>: normal.</description></item>
                    /// <item><description><b>bloody</b>: bloody.</description></item>
                    /// <item><description><b>explosion</b>: explosion and smoke.</description></item>
                    /// <item><description><b>outfit</b>: special outfits.</description></item>
                    /// <item><description><b>logo</b>: special logos.</description></item>
                    /// <item><description><b>weapon</b>: weapons.</description></item>
                    /// <item><description><b>politics</b>: political content.</description></item>
                    /// <item><description><b>violence</b>: fighting.</description></item>
                    /// <item><description><b>crowd</b>: gatherings.</description></item>
                    /// <item><description><b>parade</b>: parades.</description></item>
                    /// <item><description><b>carcrash</b>: car crashes.</description></item>
                    /// <item><description><b>flag</b>: flags.</description></item>
                    /// <item><description><b>location</b>: landmarks.</description></item>
                    /// <item><description><b>others</b>: others.</description></item>
                    /// </list>
                    /// <para>If the scene is <b>ad</b>, valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>normal</b>: normal.</description></item>
                    /// <item><description><b>ad</b>: other ads.</description></item>
                    /// <item><description><b>politics</b>: text containing political content.</description></item>
                    /// <item><description><b>porn</b>: text containing pornographic content.</description></item>
                    /// <item><description><b>abuse</b>: text containing abusive content.</description></item>
                    /// <item><description><b>terrorism</b>: text containing terrorism content.</description></item>
                    /// <item><description><b>contraband</b>: text containing contraband content.</description></item>
                    /// <item><description><b>spam</b>: text containing other spam content.</description></item>
                    /// <item><description><b>npx</b>: intrusive ads.</description></item>
                    /// <item><description><b>qrcode</b>: QR codes.</description></item>
                    /// <item><description><b>programCode</b>: mini program codes.</description></item>
                    /// </list>
                    /// <para>If the scene is <b>live</b>, valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>normal</b>: normal.</description></item>
                    /// <item><description><b>meaningless</b>: no content in the image, such as a black or white screen.</description></item>
                    /// <item><description><b>PIP</b>: Picture-in-Picture (PiP).</description></item>
                    /// <item><description><b>smoking</b>: smoking.</description></item>
                    /// <item><description><b>drivelive</b>: live streaming in a vehicle.</description></item>
                    /// </list>
                    /// <para>If the scene is <b>logo</b>, valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>normal</b>: normal.</description></item>
                    /// <item><description><b>TV</b>: regulated logos.</description></item>
                    /// <item><description><b>trademark</b>: trademarks.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>porn</para>
                    /// </summary>
                    [NameInMap("Label")]
                    [Validation(Required=false)]
                    public string Label { get; set; }

                    /// <summary>
                    /// <para>The moderation scene. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>porn</b>: pornography detection.</description></item>
                    /// <item><description><b>terrorism</b>: terrorism and political content detection.</description></item>
                    /// <item><description><b>ad</b>: image and text violation detection.</description></item>
                    /// <item><description><b>live</b>: undesirable scene detection.</description></item>
                    /// <item><description><b>logo</b>: image logo detection.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>porn</para>
                    /// </summary>
                    [NameInMap("Scene")]
                    [Validation(Required=false)]
                    public string Scene { get; set; }

                    /// <summary>
                    /// <para>The score of the image that hits the label. Valid values: <c>[0, 100]</c>. The score indicates the probability that the image belongs to the corresponding label category. A higher score indicates higher accuracy.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100.00000</para>
                    /// </summary>
                    [NameInMap("Score")]
                    [Validation(Required=false)]
                    public string Score { get; set; }

                    /// <summary>
                    /// <para>The suggestion for the content moderation result. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>block</b>: violation.</description></item>
                    /// <item><description><b>review</b>: suspected.</description></item>
                    /// <item><description><b>pass</b>: passed.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>pass</para>
                    /// </summary>
                    [NameInMap("Suggestion")]
                    [Validation(Required=false)]
                    public string Suggestion { get; set; }

                }

                /// <summary>
                /// <para>The suggestion for the content moderation result. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>block</b>: violation.</description></item>
                /// <item><description><b>review</b>: suspected.</description></item>
                /// <item><description><b>pass</b>: passed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>pass</para>
                /// </summary>
                [NameInMap("Suggestion")]
                [Validation(Required=false)]
                public string Suggestion { get; set; }

                /// <summary>
                /// <para>The image category. Valid value: <b>cover</b> (thumbnail).</para>
                /// 
                /// <b>Example:</b>
                /// <para>cover</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The URL of the image.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://www.test.com/****.jpg">http://www.test.com/****.jpg</a></para>
                /// </summary>
                [NameInMap("Url")]
                [Validation(Required=false)]
                public string Url { get; set; }

            }

            /// <summary>
            /// <para>The category of the content moderation result. Multiple values are separated by commas (,). Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>porn</b>: pornographic content.</description></item>
            /// <item><description><b>terrorism</b>: terrorism and political content.</description></item>
            /// <item><description><b>ad</b>: image and text violations.</description></item>
            /// <item><description><b>live</b>: undesirable scenes.</description></item>
            /// <item><description><b>logo</b>: image logos.</description></item>
            /// <item><description><b>audio</b>: audio anti-spam.</description></item>
            /// <item><description><b>normal</b>: normal.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>porn</para>
            /// </summary>
            [NameInMap("Label")]
            [Validation(Required=false)]
            public string Label { get; set; }

            /// <summary>
            /// <para>The suggestion for the content moderation result. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>block</b>: violation.</description></item>
            /// <item><description><b>review</b>: suspected.</description></item>
            /// <item><description><b>pass</b>: passed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>pass</para>
            /// </summary>
            [NameInMap("Suggestion")]
            [Validation(Required=false)]
            public string Suggestion { get; set; }

            /// <summary>
            /// <para>The text moderation result.</para>
            /// </summary>
            [NameInMap("TextResult")]
            [Validation(Required=false)]
            public List<GetMediaAuditResultResponseBodyMediaAuditResultTextResult> TextResult { get; set; }
            public class GetMediaAuditResultResponseBodyMediaAuditResultTextResult : TeaModel {
                /// <summary>
                /// <para>The moderated text content.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Hotline 123****</para>
                /// </summary>
                [NameInMap("Content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The category of the moderation result. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>spam</b>: spam.</description></item>
                /// <item><description><b>ad</b>: ads.</description></item>
                /// <item><description><b>abuse</b>: abuse.</description></item>
                /// <item><description><b>flood</b>: flooding.</description></item>
                /// <item><description><b>contraband</b>: contraband.</description></item>
                /// <item><description><b>meaningless</b>: meaningless.</description></item>
                /// <item><description><b>normal</b>: normal.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>ad</para>
                /// </summary>
                [NameInMap("Label")]
                [Validation(Required=false)]
                public string Label { get; set; }

                /// <summary>
                /// <para>The moderation scene. Fixed value: <b>antispam</b>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>antispam</para>
                /// </summary>
                [NameInMap("Scene")]
                [Validation(Required=false)]
                public string Scene { get; set; }

                /// <summary>
                /// <para>The score of the text snapshot that hits the label. Valid values: <c>[0, 100]</c>. The score indicates the probability that the text belongs to the corresponding label category. A higher score indicates higher accuracy.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100.00000</para>
                /// </summary>
                [NameInMap("Score")]
                [Validation(Required=false)]
                public string Score { get; set; }

                /// <summary>
                /// <para>The suggestion for the content moderation result. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>block</b>: violation.</description></item>
                /// <item><description><b>review</b>: suspected.</description></item>
                /// <item><description><b>pass</b>: passed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>pass</para>
                /// </summary>
                [NameInMap("Suggestion")]
                [Validation(Required=false)]
                public string Suggestion { get; set; }

                /// <summary>
                /// <para>The text categorization. Valid value: <b>title</b> (title).</para>
                /// 
                /// <b>Example:</b>
                /// <para>title</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The video moderation result.</para>
            /// </summary>
            [NameInMap("VideoResult")]
            [Validation(Required=false)]
            public GetMediaAuditResultResponseBodyMediaAuditResultVideoResult VideoResult { get; set; }
            public class GetMediaAuditResultResponseBodyMediaAuditResultVideoResult : TeaModel {
                /// <summary>
                /// <para>The ad moderation result.</para>
                /// </summary>
                [NameInMap("AdResult")]
                [Validation(Required=false)]
                public GetMediaAuditResultResponseBodyMediaAuditResultVideoResultAdResult AdResult { get; set; }
                public class GetMediaAuditResultResponseBodyMediaAuditResultVideoResultAdResult : TeaModel {
                    /// <summary>
                    /// <para>The average score of the video snapshots that hit the label. Valid values: <c>[0, 100]</c>. The precision is 10 decimal places. The score indicates the probability that the video snapshot belongs to the corresponding label category. A higher score indicates higher accuracy.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100</para>
                    /// </summary>
                    [NameInMap("AverageScore")]
                    [Validation(Required=false)]
                    public string AverageScore { get; set; }

                    /// <summary>
                    /// <para>The categories of the moderation results and the number of video snapshots for each category.</para>
                    /// </summary>
                    [NameInMap("CounterList")]
                    [Validation(Required=false)]
                    public List<GetMediaAuditResultResponseBodyMediaAuditResultVideoResultAdResultCounterList> CounterList { get; set; }
                    public class GetMediaAuditResultResponseBodyMediaAuditResultVideoResultAdResultCounterList : TeaModel {
                        /// <summary>
                        /// <para>The number of video snapshots.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>12</para>
                        /// </summary>
                        [NameInMap("Count")]
                        [Validation(Required=false)]
                        public int? Count { get; set; }

                        /// <summary>
                        /// <para>The category of the ad moderation result. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><b>normal</b>: normal.</description></item>
                        /// <item><description><b>ad</b>: other ads.</description></item>
                        /// <item><description><b>politics</b>: text containing political content.</description></item>
                        /// <item><description><b>porn</b>: text containing pornographic content.</description></item>
                        /// <item><description><b>abuse</b>: text containing abusive content.</description></item>
                        /// <item><description><b>terrorism</b>: text containing terrorism content.</description></item>
                        /// <item><description><b>contraband</b>: text containing contraband content.</description></item>
                        /// <item><description><b>spam</b>: text containing other spam content.</description></item>
                        /// <item><description><b>npx</b>: intrusive ads.</description></item>
                        /// <item><description><b>qrcode</b>: QR codes.</description></item>
                        /// <item><description><b>programCode</b>: mini program codes.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>ad</para>
                        /// </summary>
                        [NameInMap("Label")]
                        [Validation(Required=false)]
                        public string Label { get; set; }

                    }

                    /// <summary>
                    /// <para>The category of the ad moderation result. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>normal</b>: normal.</description></item>
                    /// <item><description><b>ad</b>: other ads.</description></item>
                    /// <item><description><b>politics</b>: text containing political content.</description></item>
                    /// <item><description><b>porn</b>: text containing pornographic content.</description></item>
                    /// <item><description><b>abuse</b>: text containing abusive content.</description></item>
                    /// <item><description><b>terrorism</b>: text containing terrorism content.</description></item>
                    /// <item><description><b>contraband</b>: text containing contraband content.</description></item>
                    /// <item><description><b>spam</b>: text containing other spam content.</description></item>
                    /// <item><description><b>npx</b>: intrusive ads.</description></item>
                    /// <item><description><b>qrcode</b>: QR codes.</description></item>
                    /// <item><description><b>programCode</b>: mini program codes.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ad</para>
                    /// </summary>
                    [NameInMap("Label")]
                    [Validation(Required=false)]
                    public string Label { get; set; }

                    /// <summary>
                    /// <para>The highest score of the video snapshots that hit the label. Valid values: <c>[0, 100]</c>. The precision is 10 decimal places. The score indicates the probability that the video snapshot belongs to the corresponding label category. A higher score indicates higher accuracy.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100</para>
                    /// </summary>
                    [NameInMap("MaxScore")]
                    [Validation(Required=false)]
                    public string MaxScore { get; set; }

                    /// <summary>
                    /// <para>The suggestion for the content moderation result. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>block</b>: violation.</description></item>
                    /// <item><description><b>review</b>: suspected.</description></item>
                    /// <item><description><b>pass</b>: passed.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>block</para>
                    /// </summary>
                    [NameInMap("Suggestion")]
                    [Validation(Required=false)]
                    public string Suggestion { get; set; }

                    /// <summary>
                    /// <para>The information about the video snapshots with the highest scores for the hit label.</para>
                    /// </summary>
                    [NameInMap("TopList")]
                    [Validation(Required=false)]
                    public List<GetMediaAuditResultResponseBodyMediaAuditResultVideoResultAdResultTopList> TopList { get; set; }
                    public class GetMediaAuditResultResponseBodyMediaAuditResultVideoResultAdResultTopList : TeaModel {
                        /// <summary>
                        /// <para>The category of the ad moderation result. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><b>normal</b>: normal.</description></item>
                        /// <item><description><b>ad</b>: other ads.</description></item>
                        /// <item><description><b>politics</b>: text containing political content.</description></item>
                        /// <item><description><b>porn</b>: text containing pornographic content.</description></item>
                        /// <item><description><b>abuse</b>: text containing abusive content.</description></item>
                        /// <item><description><b>terrorism</b>: text containing terrorism content.</description></item>
                        /// <item><description><b>contraband</b>: text containing contraband content.</description></item>
                        /// <item><description><b>spam</b>: text containing other spam content.</description></item>
                        /// <item><description><b>npx</b>: intrusive ads.</description></item>
                        /// <item><description><b>qrcode</b>: QR codes.</description></item>
                        /// <item><description><b>programCode</b>: mini program codes.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>ad</para>
                        /// </summary>
                        [NameInMap("Label")]
                        [Validation(Required=false)]
                        public string Label { get; set; }

                        /// <summary>
                        /// <para>The score of the video snapshot that hits the label. Valid values: <c>[0, 100]</c>. The precision is 10 decimal places. The score indicates the probability that the video snapshot belongs to the corresponding label category. A higher score indicates higher accuracy.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>100</para>
                        /// </summary>
                        [NameInMap("Score")]
                        [Validation(Required=false)]
                        public string Score { get; set; }

                        /// <summary>
                        /// <para>The position of the video snapshot in the video. Unit: milliseconds.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("Timestamp")]
                        [Validation(Required=false)]
                        public string Timestamp { get; set; }

                        /// <summary>
                        /// <para>The URL of the video snapshot.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para><a href="http://temp-testbucket.oss-cn-shanghai.aliyuncs.com/aivideocensor/****.jpg">http://temp-testbucket.oss-cn-shanghai.aliyuncs.com/aivideocensor/****.jpg</a></para>
                        /// </summary>
                        [NameInMap("Url")]
                        [Validation(Required=false)]
                        public string Url { get; set; }

                    }

                }

                /// <summary>
                /// <para>The moderation result for the GreenEnhanced route.</para>
                /// </summary>
                [NameInMap("GreenEnhancedResult")]
                [Validation(Required=false)]
                public GetMediaAuditResultResponseBodyMediaAuditResultVideoResultGreenEnhancedResult GreenEnhancedResult { get; set; }
                public class GetMediaAuditResultResponseBodyMediaAuditResultVideoResultGreenEnhancedResult : TeaModel {
                    /// <summary>
                    /// <para>The average confidence score of the matched frames. This field is left empty if no frames are matched.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>99.5</para>
                    /// </summary>
                    [NameInMap("AverageScore")]
                    [Validation(Required=false)]
                    public string AverageScore { get; set; }

                    /// <summary>
                    /// <para>The aggregation of violation label counts, including Label for the Green label and Count for the number of matched frames for the label.</para>
                    /// </summary>
                    [NameInMap("CounterList")]
                    [Validation(Required=false)]
                    public List<GetMediaAuditResultResponseBodyMediaAuditResultVideoResultGreenEnhancedResultCounterList> CounterList { get; set; }
                    public class GetMediaAuditResultResponseBodyMediaAuditResultVideoResultGreenEnhancedResultCounterList : TeaModel {
                        /// <summary>
                        /// <para>The number of video frames for the corresponding label.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("Count")]
                        [Validation(Required=false)]
                        public int? Count { get; set; }

                        /// <summary>
                        /// <para>The moderation result label.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>porn</para>
                        /// </summary>
                        [NameInMap("Label")]
                        [Validation(Required=false)]
                        public string Label { get; set; }

                    }

                    /// <summary>
                    /// <para>The union of matched native Green labels, separated by commas, such as pornographic_adultContent_tii. If no labels are matched, the value is normal.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>normal</para>
                    /// </summary>
                    [NameInMap("Label")]
                    [Validation(Required=false)]
                    public string Label { get; set; }

                    /// <summary>
                    /// <para>The maximum confidence score of the matched frames. This field is left empty if no frames are matched.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100</para>
                    /// </summary>
                    [NameInMap("MaxScore")]
                    [Validation(Required=false)]
                    public string MaxScore { get; set; }

                    /// <summary>
                    /// <para>The frame moderation conclusion, which is mapped from frameResult.riskLevel: high maps to block, medium or low maps to review, and none maps to pass.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>pass</para>
                    /// </summary>
                    [NameInMap("Suggestion")]
                    [Validation(Required=false)]
                    public string Suggestion { get; set; }

                    /// <summary>
                    /// <para>The details of the matched frames, sorted in descending order of confidence score.</para>
                    /// </summary>
                    [NameInMap("TopList")]
                    [Validation(Required=false)]
                    public List<GetMediaAuditResultResponseBodyMediaAuditResultVideoResultGreenEnhancedResultTopList> TopList { get; set; }
                    public class GetMediaAuditResultResponseBodyMediaAuditResultVideoResultGreenEnhancedResultTopList : TeaModel {
                        /// <summary>
                        /// <para>The moderation result category.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>porn</para>
                        /// </summary>
                        [NameInMap("Label")]
                        [Validation(Required=false)]
                        public string Label { get; set; }

                        /// <summary>
                        /// <para>The confidence score of the video snapshot for the matched label.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>99.5</para>
                        /// </summary>
                        [NameInMap("Score")]
                        [Validation(Required=false)]
                        public string Score { get; set; }

                        /// <summary>
                        /// <para>The position of the video snapshot in the video.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2026-01-02T03:04:05Z</para>
                        /// </summary>
                        [NameInMap("Timestamp")]
                        [Validation(Required=false)]
                        public string Timestamp { get; set; }

                        /// <summary>
                        /// <para>The URL of the video snapshot.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para><a href="https://example.com/audit/snapshot-00001.jpg">https://example.com/audit/snapshot-00001.jpg</a></para>
                        /// </summary>
                        [NameInMap("Url")]
                        [Validation(Required=false)]
                        public string Url { get; set; }

                    }

                }

                /// <summary>
                /// <para>The category of the moderation result. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>porn</b>: pornographic content.</description></item>
                /// <item><description><b>terrorism</b>: terrorism and political content.</description></item>
                /// <item><description><b>ad</b>: image and text violations.</description></item>
                /// <item><description><b>live</b>: undesirable scenes.</description></item>
                /// <item><description><b>logo</b>: image logos.</description></item>
                /// <item><description><b>normal</b>: normal.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>porn</para>
                /// </summary>
                [NameInMap("Label")]
                [Validation(Required=false)]
                public string Label { get; set; }

                /// <summary>
                /// <para>The undesirable content moderation result.</para>
                /// </summary>
                [NameInMap("LiveResult")]
                [Validation(Required=false)]
                public GetMediaAuditResultResponseBodyMediaAuditResultVideoResultLiveResult LiveResult { get; set; }
                public class GetMediaAuditResultResponseBodyMediaAuditResultVideoResultLiveResult : TeaModel {
                    /// <summary>
                    /// <para>The average score of the video snapshots that hit the label. Valid values: <c>[0, 100]</c>. The precision is 10 decimal places. The score indicates the probability that the video snapshot belongs to the corresponding label category. A higher score indicates higher accuracy.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100</para>
                    /// </summary>
                    [NameInMap("AverageScore")]
                    [Validation(Required=false)]
                    public string AverageScore { get; set; }

                    /// <summary>
                    /// <para>The categories of the undesirable moderation results and the number of video snapshots for each category.</para>
                    /// </summary>
                    [NameInMap("CounterList")]
                    [Validation(Required=false)]
                    public List<GetMediaAuditResultResponseBodyMediaAuditResultVideoResultLiveResultCounterList> CounterList { get; set; }
                    public class GetMediaAuditResultResponseBodyMediaAuditResultVideoResultLiveResultCounterList : TeaModel {
                        /// <summary>
                        /// <para>The number of video snapshots.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2</para>
                        /// </summary>
                        [NameInMap("Count")]
                        [Validation(Required=false)]
                        public int? Count { get; set; }

                        /// <summary>
                        /// <para>The category of the moderation result. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><b>normal</b>: normal.</description></item>
                        /// <item><description><b>meaningless</b>: no content in the image, such as a black or white screen.</description></item>
                        /// <item><description><b>PIP</b>: Picture-in-Picture (PiP).</description></item>
                        /// <item><description><b>smoking</b>: smoking.</description></item>
                        /// <item><description><b>drivelive</b>: live streaming in a vehicle.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>smoking</para>
                        /// </summary>
                        [NameInMap("Label")]
                        [Validation(Required=false)]
                        public string Label { get; set; }

                    }

                    /// <summary>
                    /// <para>The category of the moderation result. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>normal</b>: normal.</description></item>
                    /// <item><description><b>meaningless</b>: no content in the image, such as a black or white screen.</description></item>
                    /// <item><description><b>PIP</b>: Picture-in-Picture (PiP).</description></item>
                    /// <item><description><b>smoking</b>: smoking.</description></item>
                    /// <item><description><b>drivelive</b>: live streaming in a vehicle.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>smoking</para>
                    /// </summary>
                    [NameInMap("Label")]
                    [Validation(Required=false)]
                    public string Label { get; set; }

                    /// <summary>
                    /// <para>The highest score of the video snapshots that hit the label. Valid values: <c>[0, 100]</c>. The precision is 10 decimal places. The score indicates the probability that the video snapshot belongs to the corresponding label category. A higher score indicates higher accuracy.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100</para>
                    /// </summary>
                    [NameInMap("MaxScore")]
                    [Validation(Required=false)]
                    public string MaxScore { get; set; }

                    /// <summary>
                    /// <para>The suggestion for the content moderation result. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>block</b>: violation.</description></item>
                    /// <item><description><b>review</b>: suspected.</description></item>
                    /// <item><description><b>pass</b>: passed.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>block</para>
                    /// </summary>
                    [NameInMap("Suggestion")]
                    [Validation(Required=false)]
                    public string Suggestion { get; set; }

                    /// <summary>
                    /// <para>The information about the video snapshots with the highest scores for the hit label.</para>
                    /// </summary>
                    [NameInMap("TopList")]
                    [Validation(Required=false)]
                    public List<GetMediaAuditResultResponseBodyMediaAuditResultVideoResultLiveResultTopList> TopList { get; set; }
                    public class GetMediaAuditResultResponseBodyMediaAuditResultVideoResultLiveResultTopList : TeaModel {
                        /// <summary>
                        /// <para>The category of the moderation result. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><b>normal</b>: normal.</description></item>
                        /// <item><description><b>meaningless</b>: no content in the image, such as a black or white screen.</description></item>
                        /// <item><description><b>PIP</b>: Picture-in-Picture (PiP).</description></item>
                        /// <item><description><b>smoking</b>: smoking.</description></item>
                        /// <item><description><b>drivelive</b>: live streaming in a vehicle.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>smoking</para>
                        /// </summary>
                        [NameInMap("Label")]
                        [Validation(Required=false)]
                        public string Label { get; set; }

                        /// <summary>
                        /// <para>The score of the video snapshot that hits the label. Valid values: <c>[0, 100]</c>. The precision is 10 decimal places. The score indicates the probability that the video snapshot belongs to the corresponding label category. A higher score indicates higher accuracy.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>100</para>
                        /// </summary>
                        [NameInMap("Score")]
                        [Validation(Required=false)]
                        public string Score { get; set; }

                        /// <summary>
                        /// <para>The position of the video snapshot in the video. Unit: milliseconds.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("Timestamp")]
                        [Validation(Required=false)]
                        public string Timestamp { get; set; }

                        /// <summary>
                        /// <para>The URL of the video snapshot.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para><a href="http://temp-testbucket.oss-cn-shanghai.aliyuncs.com/aivideocensor/****.jpg">http://temp-testbucket.oss-cn-shanghai.aliyuncs.com/aivideocensor/****.jpg</a></para>
                        /// </summary>
                        [NameInMap("Url")]
                        [Validation(Required=false)]
                        public string Url { get; set; }

                    }

                }

                /// <summary>
                /// <para>The logo moderation result.</para>
                /// </summary>
                [NameInMap("LogoResult")]
                [Validation(Required=false)]
                public GetMediaAuditResultResponseBodyMediaAuditResultVideoResultLogoResult LogoResult { get; set; }
                public class GetMediaAuditResultResponseBodyMediaAuditResultVideoResultLogoResult : TeaModel {
                    /// <summary>
                    /// <para>The average score of the video snapshots that hit the label. Valid values: <c>[0, 100]</c>. The precision is 10 decimal places. The score indicates the probability that the video snapshot belongs to the corresponding label category. A higher score indicates higher accuracy.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100</para>
                    /// </summary>
                    [NameInMap("AverageScore")]
                    [Validation(Required=false)]
                    public string AverageScore { get; set; }

                    /// <summary>
                    /// <para>The categories of the moderation results and the number of video snapshots for each category.</para>
                    /// </summary>
                    [NameInMap("CounterList")]
                    [Validation(Required=false)]
                    public List<GetMediaAuditResultResponseBodyMediaAuditResultVideoResultLogoResultCounterList> CounterList { get; set; }
                    public class GetMediaAuditResultResponseBodyMediaAuditResultVideoResultLogoResultCounterList : TeaModel {
                        /// <summary>
                        /// <para>The number of video snapshots.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("Count")]
                        [Validation(Required=false)]
                        public int? Count { get; set; }

                        /// <summary>
                        /// <para>The category of the logo moderation result. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><b>normal</b>: normal.</description></item>
                        /// <item><description><b>TV</b>: regulated logos.</description></item>
                        /// <item><description><b>trademark</b>: trademarks.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>TV</para>
                        /// </summary>
                        [NameInMap("Label")]
                        [Validation(Required=false)]
                        public string Label { get; set; }

                    }

                    /// <summary>
                    /// <para>The category of the logo moderation result. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>normal</b>: normal.</description></item>
                    /// <item><description><b>TV</b>: regulated logos.</description></item>
                    /// <item><description><b>trademark</b>: trademarks.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>TV</para>
                    /// </summary>
                    [NameInMap("Label")]
                    [Validation(Required=false)]
                    public string Label { get; set; }

                    /// <summary>
                    /// <para>The highest score of the video snapshots that hit the label. Valid values: <c>[0, 100]</c>. The precision is 10 decimal places. The score indicates the probability that the video snapshot belongs to the corresponding label category. A higher score indicates higher accuracy.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100</para>
                    /// </summary>
                    [NameInMap("MaxScore")]
                    [Validation(Required=false)]
                    public string MaxScore { get; set; }

                    /// <summary>
                    /// <para>The suggestion for the content moderation result. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>block</b>: violation.</description></item>
                    /// <item><description><b>review</b>: suspected.</description></item>
                    /// <item><description><b>pass</b>: passed.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>block</para>
                    /// </summary>
                    [NameInMap("Suggestion")]
                    [Validation(Required=false)]
                    public string Suggestion { get; set; }

                    /// <summary>
                    /// <para>The information about the video snapshots with the highest scores for the hit label.</para>
                    /// </summary>
                    [NameInMap("TopList")]
                    [Validation(Required=false)]
                    public List<GetMediaAuditResultResponseBodyMediaAuditResultVideoResultLogoResultTopList> TopList { get; set; }
                    public class GetMediaAuditResultResponseBodyMediaAuditResultVideoResultLogoResultTopList : TeaModel {
                        /// <summary>
                        /// <para>The category of the logo moderation result. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><b>normal</b>: normal.</description></item>
                        /// <item><description><b>TV</b>: regulated logos.</description></item>
                        /// <item><description><b>trademark</b>: trademarks.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>TV</para>
                        /// </summary>
                        [NameInMap("Label")]
                        [Validation(Required=false)]
                        public string Label { get; set; }

                        /// <summary>
                        /// <para>The score of the video snapshot that hits the label. Valid values: <c>[0, 100]</c>. The precision is 10 decimal places. The score indicates the probability that the video snapshot belongs to the corresponding label category. A higher score indicates higher accuracy.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>100</para>
                        /// </summary>
                        [NameInMap("Score")]
                        [Validation(Required=false)]
                        public string Score { get; set; }

                        /// <summary>
                        /// <para>The position of the video snapshot in the video. Unit: milliseconds.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>16</para>
                        /// </summary>
                        [NameInMap("Timestamp")]
                        [Validation(Required=false)]
                        public string Timestamp { get; set; }

                        /// <summary>
                        /// <para>The URL of the video snapshot.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para><a href="http://temp-testbucket.oss-cn-shanghai.aliyuncs.com/aivideocensor/****.jpg">http://temp-testbucket.oss-cn-shanghai.aliyuncs.com/aivideocensor/****.jpg</a></para>
                        /// </summary>
                        [NameInMap("Url")]
                        [Validation(Required=false)]
                        public string Url { get; set; }

                    }

                }

                /// <summary>
                /// <para>The pornography detection result.</para>
                /// </summary>
                [NameInMap("PornResult")]
                [Validation(Required=false)]
                public GetMediaAuditResultResponseBodyMediaAuditResultVideoResultPornResult PornResult { get; set; }
                public class GetMediaAuditResultResponseBodyMediaAuditResultVideoResultPornResult : TeaModel {
                    /// <summary>
                    /// <para>The average score of the video snapshots that hit the label. Valid values: <c>[0, 100]</c>. The precision is 10 decimal places. The score indicates the probability that the video snapshot belongs to the corresponding label category. A higher score indicates higher accuracy.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100</para>
                    /// </summary>
                    [NameInMap("AverageScore")]
                    [Validation(Required=false)]
                    public string AverageScore { get; set; }

                    /// <summary>
                    /// <para>The categories of the moderation results and the number of video snapshots for each category.</para>
                    /// </summary>
                    [NameInMap("CounterList")]
                    [Validation(Required=false)]
                    public List<GetMediaAuditResultResponseBodyMediaAuditResultVideoResultPornResultCounterList> CounterList { get; set; }
                    public class GetMediaAuditResultResponseBodyMediaAuditResultVideoResultPornResultCounterList : TeaModel {
                        /// <summary>
                        /// <para>The number of video snapshots.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("Count")]
                        [Validation(Required=false)]
                        public int? Count { get; set; }

                        /// <summary>
                        /// <para>The pornography detection result. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><b>porn</b>: pornography.</description></item>
                        /// <item><description><b>sexy</b>: sexy.</description></item>
                        /// <item><description><b>normal</b>: normal.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>porn</para>
                        /// </summary>
                        [NameInMap("Label")]
                        [Validation(Required=false)]
                        public string Label { get; set; }

                    }

                    /// <summary>
                    /// <para>The pornography detection result. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>porn</b>: pornography.</description></item>
                    /// <item><description><b>sexy</b>: sexy.</description></item>
                    /// <item><description><b>normal</b>: normal.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>porn</para>
                    /// </summary>
                    [NameInMap("Label")]
                    [Validation(Required=false)]
                    public string Label { get; set; }

                    /// <summary>
                    /// <para>The highest score of the video snapshots that hit the label. Valid values: <c>[0, 100]</c>. The precision is 10 decimal places. The score indicates the probability that the video snapshot belongs to the corresponding label category. A higher score indicates higher accuracy.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100</para>
                    /// </summary>
                    [NameInMap("MaxScore")]
                    [Validation(Required=false)]
                    public string MaxScore { get; set; }

                    /// <summary>
                    /// <para>The suggestion for the pornography detection result. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>block</b>: violation.</description></item>
                    /// <item><description><b>review</b>: suspected.</description></item>
                    /// <item><description><b>pass</b>: passed.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>pass</para>
                    /// </summary>
                    [NameInMap("Suggestion")]
                    [Validation(Required=false)]
                    public string Suggestion { get; set; }

                    /// <summary>
                    /// <para>The information about the video snapshots with the highest scores for the hit label.</para>
                    /// </summary>
                    [NameInMap("TopList")]
                    [Validation(Required=false)]
                    public List<GetMediaAuditResultResponseBodyMediaAuditResultVideoResultPornResultTopList> TopList { get; set; }
                    public class GetMediaAuditResultResponseBodyMediaAuditResultVideoResultPornResultTopList : TeaModel {
                        /// <summary>
                        /// <para>The pornography detection result. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><b>porn</b>: pornography.</description></item>
                        /// <item><description><b>sexy</b>: sexy.</description></item>
                        /// <item><description><b>normal</b>: normal.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>porn</para>
                        /// </summary>
                        [NameInMap("Label")]
                        [Validation(Required=false)]
                        public string Label { get; set; }

                        /// <summary>
                        /// <para>The score of the video snapshot that hits the label. Valid values: <c>[0, 100]</c>. The precision is 10 decimal places. The score indicates the probability that the video snapshot belongs to the corresponding label category. A higher score indicates higher accuracy.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>100.0000</para>
                        /// </summary>
                        [NameInMap("Score")]
                        [Validation(Required=false)]
                        public string Score { get; set; }

                        /// <summary>
                        /// <para>The position of the video snapshot in the video. Unit: milliseconds.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>3005</para>
                        /// </summary>
                        [NameInMap("Timestamp")]
                        [Validation(Required=false)]
                        public string Timestamp { get; set; }

                        /// <summary>
                        /// <para>The URL of the video snapshot.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para><a href="http://temp-testbucket.oss-cn-shanghai.aliyuncs.com/aivideocensor/****.jpg">http://temp-testbucket.oss-cn-shanghai.aliyuncs.com/aivideocensor/****.jpg</a></para>
                        /// </summary>
                        [NameInMap("Url")]
                        [Validation(Required=false)]
                        public string Url { get; set; }

                    }

                }

                /// <summary>
                /// <para>The suggestion for the content moderation result. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>block</b>: violation.</description></item>
                /// <item><description><b>review</b>: suspected.</description></item>
                /// <item><description><b>pass</b>: passed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>pass</para>
                /// </summary>
                [NameInMap("Suggestion")]
                [Validation(Required=false)]
                public string Suggestion { get; set; }

                /// <summary>
                /// <para>The moderation result for terrorism and political content.</para>
                /// </summary>
                [NameInMap("TerrorismResult")]
                [Validation(Required=false)]
                public GetMediaAuditResultResponseBodyMediaAuditResultVideoResultTerrorismResult TerrorismResult { get; set; }
                public class GetMediaAuditResultResponseBodyMediaAuditResultVideoResultTerrorismResult : TeaModel {
                    /// <summary>
                    /// <para>The average score of the video snapshots that hit the label. Valid values: <c>[0, 100]</c>. The precision is 10 decimal places. The score indicates the probability that the video snapshot belongs to the corresponding label category. A higher score indicates higher accuracy.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100</para>
                    /// </summary>
                    [NameInMap("AverageScore")]
                    [Validation(Required=false)]
                    public string AverageScore { get; set; }

                    /// <summary>
                    /// <para>The categories of terrorism and political content moderation results and the number of video snapshots for each category.</para>
                    /// </summary>
                    [NameInMap("CounterList")]
                    [Validation(Required=false)]
                    public List<GetMediaAuditResultResponseBodyMediaAuditResultVideoResultTerrorismResultCounterList> CounterList { get; set; }
                    public class GetMediaAuditResultResponseBodyMediaAuditResultVideoResultTerrorismResultCounterList : TeaModel {
                        /// <summary>
                        /// <para>The number of video snapshots for the terrorism and political content moderation result.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("Count")]
                        [Validation(Required=false)]
                        public int? Count { get; set; }

                        /// <summary>
                        /// <para>The moderation label for terrorism and political content. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><b>normal</b>: normal</description></item>
                        /// <item><description><b>bloody</b>: bloody scenes</description></item>
                        /// <item><description><b>explosion</b>: explosions or smoke</description></item>
                        /// <item><description><b>outfit</b>: special outfits</description></item>
                        /// <item><description><b>logo</b>: special logos</description></item>
                        /// <item><description><b>weapon</b>: weapons</description></item>
                        /// <item><description><b>politics</b>: political content</description></item>
                        /// <item><description><b>violence</b>: fighting or violence</description></item>
                        /// <item><description><b>crowd</b>: crowd gathering</description></item>
                        /// <item><description><b>parade</b>: parades</description></item>
                        /// <item><description><b>carcrash</b>: car crash scenes</description></item>
                        /// <item><description><b>flag</b>: flags</description></item>
                        /// <item><description><b>location</b>: landmarks</description></item>
                        /// <item><description><b>others</b>: other content</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>outfit</para>
                        /// </summary>
                        [NameInMap("Label")]
                        [Validation(Required=false)]
                        public string Label { get; set; }

                    }

                    /// <summary>
                    /// <para>The moderation label for terrorism and political content. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>normal</b>: normal</description></item>
                    /// <item><description><b>bloody</b>: bloody scenes</description></item>
                    /// <item><description><b>explosion</b>: explosions or smoke</description></item>
                    /// <item><description><b>outfit</b>: special outfits</description></item>
                    /// <item><description><b>logo</b>: special logos</description></item>
                    /// <item><description><b>weapon</b>: weapons</description></item>
                    /// <item><description><b>politics</b>: political content</description></item>
                    /// <item><description><b>violence</b>: fighting or violence</description></item>
                    /// <item><description><b>crowd</b>: crowd gathering</description></item>
                    /// <item><description><b>parade</b>: parades</description></item>
                    /// <item><description><b>carcrash</b>: car crash scenes</description></item>
                    /// <item><description><b>flag</b>: flags</description></item>
                    /// <item><description><b>location</b>: landmarks</description></item>
                    /// <item><description><b>others</b>: other content</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>normal</para>
                    /// </summary>
                    [NameInMap("Label")]
                    [Validation(Required=false)]
                    public string Label { get; set; }

                    /// <summary>
                    /// <para>The highest score of the video snapshots that hit the label. Valid values: <c>[0, 100]</c>. The precision is 10 decimal places. The score indicates the probability that the video snapshot belongs to the corresponding label category. A higher score indicates higher accuracy.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100</para>
                    /// </summary>
                    [NameInMap("MaxScore")]
                    [Validation(Required=false)]
                    public string MaxScore { get; set; }

                    /// <summary>
                    /// <para>The moderation suggestion for terrorism and political content. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>block</b>: The content is blocked.</description></item>
                    /// <item><description><b>review</b>: The content requires manual review.</description></item>
                    /// <item><description><b>pass</b>: The content passes the review.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>pass</para>
                    /// </summary>
                    [NameInMap("Suggestion")]
                    [Validation(Required=false)]
                    public string Suggestion { get; set; }

                    /// <summary>
                    /// <para>The information about the video snapshots with the highest scores for the hit label.</para>
                    /// </summary>
                    [NameInMap("TopList")]
                    [Validation(Required=false)]
                    public List<GetMediaAuditResultResponseBodyMediaAuditResultVideoResultTerrorismResultTopList> TopList { get; set; }
                    public class GetMediaAuditResultResponseBodyMediaAuditResultVideoResultTerrorismResultTopList : TeaModel {
                        /// <summary>
                        /// <para>The moderation label for terrorism and political content. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><b>normal</b>: normal</description></item>
                        /// <item><description><b>bloody</b>: bloody scenes</description></item>
                        /// <item><description><b>explosion</b>: explosions or smoke</description></item>
                        /// <item><description><b>outfit</b>: special outfits</description></item>
                        /// <item><description><b>logo</b>: special logos</description></item>
                        /// <item><description><b>weapon</b>: weapons</description></item>
                        /// <item><description><b>politics</b>: political content</description></item>
                        /// <item><description><b>violence</b>: fighting or violence</description></item>
                        /// <item><description><b>crowd</b>: crowd gathering</description></item>
                        /// <item><description><b>parade</b>: parades</description></item>
                        /// <item><description><b>carcrash</b>: car crash scenes</description></item>
                        /// <item><description><b>flag</b>: flags</description></item>
                        /// <item><description><b>location</b>: landmarks</description></item>
                        /// <item><description><b>others</b>: other content</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>normal</para>
                        /// </summary>
                        [NameInMap("Label")]
                        [Validation(Required=false)]
                        public string Label { get; set; }

                        /// <summary>
                        /// <para>The score of the video snapshot that hits the label. Valid values: <c>[0, 100]</c>. The precision is 10 decimal places. The score indicates the probability that the video snapshot belongs to the corresponding label category. A higher score indicates higher accuracy.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>100.000</para>
                        /// </summary>
                        [NameInMap("Score")]
                        [Validation(Required=false)]
                        public string Score { get; set; }

                        /// <summary>
                        /// <para>The position of the video snapshot in the video. Unit: milliseconds.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>3005</para>
                        /// </summary>
                        [NameInMap("Timestamp")]
                        [Validation(Required=false)]
                        public string Timestamp { get; set; }

                        /// <summary>
                        /// <para>The URL of the video snapshot.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para><a href="http://temp-testbucket.oss-cn-shanghai.aliyuncs.com/aivideocensor/****.jpg">http://temp-testbucket.oss-cn-shanghai.aliyuncs.com/aivideocensor/****.jpg</a></para>
                        /// </summary>
                        [NameInMap("Url")]
                        [Validation(Required=false)]
                        public string Url { get; set; }

                    }

                }

            }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CB7D7232-1AB2-40FE-B8D5-****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
