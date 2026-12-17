// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class ImAuditResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether the queries per second (QPS) limit for image moderation is exceeded. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The limit is exceeded.</description></item>
        /// <item><description>false: The limit is not exceeded.
        /// The default QPS limit for image moderation is 5.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ImageQuotaExceed")]
        [Validation(Required=false)]
        public bool? ImageQuotaExceed { get; set; }

        /// <summary>
        /// <para>The image moderation results. If the call is successful (code=200), the results contain one or more elements. For more information about the parameters, see <a href="https://help.aliyun.com/document_detail/268644.html">Return data of the image and text moderation API</a>.</para>
        /// </summary>
        [NameInMap("ImageResults")]
        [Validation(Required=false)]
        public ImAuditResponseBodyImageResults ImageResults { get; set; }
        public class ImAuditResponseBodyImageResults : TeaModel {
            /// <summary>
            /// <para>The image moderation results.</para>
            /// </summary>
            [NameInMap("result")]
            [Validation(Required=false)]
            public List<ImAuditResponseBodyImageResultsResult> Result { get; set; }
            public class ImAuditResponseBodyImageResultsResult : TeaModel {
                /// <summary>
                /// <para>The error code, which is the same as the HTTP status code. This parameter is not returned if the operation is successful.</para>
                /// 
                /// <b>Example:</b>
                /// <para>200</para>
                /// </summary>
                [NameInMap("code")]
                [Validation(Required=false)]
                public long? Code { get; set; }

                /// <summary>
                /// <para>The data ID of the moderated object.</para>
                /// <remarks>
                /// <para>If dataId is specified in the request parameters, the corresponding dataId is returned.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>uuid-1234-1234-1234</para>
                /// </summary>
                [NameInMap("dataId")]
                [Validation(Required=false)]
                public string DataId { get; set; }

                /// <summary>
                /// <para>The additional information. In the ad scenario, this parameter may return the following content:
                /// hitLibInfo: the information about the custom text library that is hit by the text in the image. The value is an array. For more information about the structure, see <a href="https://help.aliyun.com/document_detail/268644.html">hitLibInfo</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;hitLibInfo&quot;:[{&quot;context&quot;:&quot;Test video&quot;,&quot;libCode&quot;:&quot;1234567&quot;,&quot;libName&quot;:&quot;Similar text library a&quot;}]}</para>
                /// </summary>
                [NameInMap("extras")]
                [Validation(Required=false)]
                public Dictionary<string, object> Extras { get; set; }

                /// <summary>
                /// <para>The response message of the request.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ok</para>
                /// </summary>
                [NameInMap("msg")]
                [Validation(Required=false)]
                public string Msg { get; set; }

                /// <summary>
                /// <para>The returned results. If the call is successful, the results contain one or more elements. Each element is a struct.</para>
                /// </summary>
                [NameInMap("results")]
                [Validation(Required=false)]
                public List<ImAuditResponseBodyImageResultsResultResults> Results { get; set; }
                public class ImAuditResponseBodyImageResultsResultResults : TeaModel {
                    /// <summary>
                    /// <para>The category of the moderation result. The categories vary based on the moderation scenario. Details:</para>
                    /// <list type="bullet">
                    /// <item><description><para>Categories for the porn scenario:</para>
                    /// <list type="bullet">
                    /// <item><description><para>normal: normal.</para>
                    /// </description></item>
                    /// <item><description><para>sexy: sexy.</para>
                    /// </description></item>
                    /// <item><description><para>porn: pornographic.</para>
                    /// </description></item>
                    /// </list>
                    /// </description></item>
                    /// <item><description><para>Categories for the terrorism scenario:</para>
                    /// <list type="bullet">
                    /// <item><description><para>normal: normal.</para>
                    /// </description></item>
                    /// <item><description><para>bloody: bloody.</para>
                    /// </description></item>
                    /// <item><description><para>explosion: explosion and smoke.</para>
                    /// </description></item>
                    /// <item><description><para>outfit: special outfit.</para>
                    /// </description></item>
                    /// <item><description><para>logo: special logo.</para>
                    /// </description></item>
                    /// <item><description><para>weapon: weapon.</para>
                    /// </description></item>
                    /// <item><description><para>politics: political content.</para>
                    /// </description></item>
                    /// <item><description><para>violence: violence.</para>
                    /// </description></item>
                    /// <item><description><para>crowd: crowd.</para>
                    /// </description></item>
                    /// <item><description><para>parade: parade.</para>
                    /// </description></item>
                    /// <item><description><para>carcrash: car crash.</para>
                    /// </description></item>
                    /// <item><description><para>flag: flag.</para>
                    /// </description></item>
                    /// <item><description><para>location: landmark.</para>
                    /// </description></item>
                    /// <item><description><para>others: others.</para>
                    /// </description></item>
                    /// </list>
                    /// </description></item>
                    /// <item><description><para>Categories for the ad scenario:</para>
                    /// <list type="bullet">
                    /// <item><description><para>normal: normal.</para>
                    /// </description></item>
                    /// <item><description><para>ad: other ads.</para>
                    /// </description></item>
                    /// <item><description><para>politics: political content in text.</para>
                    /// </description></item>
                    /// <item><description><para>porn: pornographic content in text.</para>
                    /// </description></item>
                    /// <item><description><para>abuse: abusive content in text.</para>
                    /// </description></item>
                    /// <item><description><para>terrorism: terrorist content in text.</para>
                    /// </description></item>
                    /// <item><description><para>contraband: contraband content in text.</para>
                    /// </description></item>
                    /// <item><description><para>spam: other spam content in text.</para>
                    /// </description></item>
                    /// <item><description><para>npx: nuisance ad.</para>
                    /// </description></item>
                    /// <item><description><para>qrcode: QR code.</para>
                    /// </description></item>
                    /// <item><description><para>programCode: mini program code.</para>
                    /// </description></item>
                    /// </list>
                    /// </description></item>
                    /// <item><description><para>Categories for the qrcode scenario:</para>
                    /// <list type="bullet">
                    /// <item><description><para>normal: normal.</para>
                    /// </description></item>
                    /// <item><description><para>qrcode: QR code.</para>
                    /// </description></item>
                    /// <item><description><para>programCode: mini program code.</para>
                    /// </description></item>
                    /// </list>
                    /// </description></item>
                    /// <item><description><para>Categories for the live scenario:</para>
                    /// <list type="bullet">
                    /// <item><description><para>normal: normal.</para>
                    /// </description></item>
                    /// <item><description><para>meaningless: no content in the image, such as a black or white screen.</para>
                    /// </description></item>
                    /// <item><description><para>PIP: picture-in-picture.</para>
                    /// </description></item>
                    /// <item><description><para>smoking: smoking.</para>
                    /// </description></item>
                    /// <item><description><para>drivelive: in-car live streaming.</para>
                    /// </description></item>
                    /// </list>
                    /// </description></item>
                    /// <item><description><para>Categories for the logo scenario:</para>
                    /// <list type="bullet">
                    /// <item><description><para>normal: normal.</para>
                    /// </description></item>
                    /// <item><description><para>TV: controlled logo.</para>
                    /// </description></item>
                    /// <item><description><para>trademark: trademark.</para>
                    /// </description></item>
                    /// </list>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>sexy</para>
                    /// </summary>
                    [NameInMap("Label")]
                    [Validation(Required=false)]
                    public string Label { get; set; }

                    /// <summary>
                    /// <para>The confidence level. Valid values: 0 to 100. A value of 0 indicates the lowest confidence level, and a value of 100 indicates the highest confidence level. If suggestion is pass, a higher confidence level indicates a higher probability that the content is normal. If suggestion is review or block, a lower confidence level indicates a higher probability of a content violation.</para>
                    /// <remarks>
                    /// <para>This value is for reference only. Do not use this value in your business logic. Use the suggestion and label (or sublabel returned by some operations) results to determine content violations.</para>
                    /// </remarks>
                    /// 
                    /// <b>Example:</b>
                    /// <para>91.54</para>
                    /// </summary>
                    [NameInMap("Rate")]
                    [Validation(Required=false)]
                    public double? Rate { get; set; }

                    /// <summary>
                    /// <para>The image moderation scenario. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para>porn: intelligent pornography detection for images.</para>
                    /// </description></item>
                    /// <item><description><para>terrorism: terrorist and political content detection for images.</para>
                    /// </description></item>
                    /// <item><description><para>ad: ad and text violation detection.</para>
                    /// </description></item>
                    /// <item><description><para>qrcode: QR code detection for images.</para>
                    /// </description></item>
                    /// <item><description><para>live: undesirable scene detection for images.</para>
                    /// </description></item>
                    /// <item><description><para>logo: logo detection for images.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>porn</para>
                    /// </summary>
                    [NameInMap("Scene")]
                    [Validation(Required=false)]
                    public string Scene { get; set; }

                    /// <summary>
                    /// <para>The recommended operation to execute. Valid values for what to do next:</para>
                    /// <list type="bullet">
                    /// <item><description><para>pass: The content is normal, and no further operation is required.</para>
                    /// </description></item>
                    /// <item><description><para>review: The result is uncertain, and manual review is required.</para>
                    /// </description></item>
                    /// <item><description><para>block: The content violates regulations. Delete the content or restrict its public access.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>block</para>
                    /// </summary>
                    [NameInMap("Suggestion")]
                    [Validation(Required=false)]
                    public string Suggestion { get; set; }

                    /// <summary>
                    /// <para>The temporary access URLs of each frame image after truncation. This parameter is returned if the image to be moderated is truncated because it is too long.</para>
                    /// </summary>
                    [NameInMap("frames")]
                    [Validation(Required=false)]
                    public List<ImAuditResponseBodyImageResultsResultResultsFrames> Frames { get; set; }
                    public class ImAuditResponseBodyImageResultsResultResultsFrames : TeaModel {
                        /// <summary>
                        /// <para>The confidence score. Valid values: 0 to 100. A higher confidence score indicates a higher credibility of the moderation result. Do not use this score in your business logic.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>89.85</para>
                        /// </summary>
                        [NameInMap("rate")]
                        [Validation(Required=false)]
                        public float? Rate { get; set; }

                        /// <summary>
                        /// <para>The temporary access URL of the truncated image. The URL is valid for 5 minutes.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para><a href="http://example.com/test-01.jpg">http://example.com/test-01.jpg</a></para>
                        /// </summary>
                        [NameInMap("url")]
                        [Validation(Required=false)]
                        public string Url { get; set; }

                    }

                    /// <summary>
                    /// <para>The information about the risk keywords hit by the ad text in the image. This parameter is returned when the image contains ads or text violations.</para>
                    /// </summary>
                    [NameInMap("hintWordsInfo")]
                    [Validation(Required=false)]
                    public List<ImAuditResponseBodyImageResultsResultResultsHintWordsInfo> HintWordsInfo { get; set; }
                    public class ImAuditResponseBodyImageResultsResultResultsHintWordsInfo : TeaModel {
                        /// <summary>
                        /// <para>The content of the risk keyword hit by the text.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Sensitive keyword</para>
                        /// </summary>
                        [NameInMap("context")]
                        [Validation(Required=false)]
                        public string Context { get; set; }

                    }

                    /// <summary>
                    /// <para>The recognized logo information. This parameter is returned when the image contains a logo.</para>
                    /// </summary>
                    [NameInMap("logoData")]
                    [Validation(Required=false)]
                    public List<ImAuditResponseBodyImageResultsResultResultsLogoData> LogoData { get; set; }
                    public class ImAuditResponseBodyImageResultsResultResultsLogoData : TeaModel {
                        /// <summary>
                        /// <para>The height of the logo area. Unit: pixels.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>106</para>
                        /// </summary>
                        [NameInMap("h")]
                        [Validation(Required=false)]
                        public float? H { get; set; }

                        /// <summary>
                        /// <para>The name of the recognized logo.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Hunan TV</para>
                        /// </summary>
                        [NameInMap("name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>The type of the recognized logo. Valid values: TV (TV station logo).</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>TV</para>
                        /// </summary>
                        [NameInMap("type")]
                        [Validation(Required=false)]
                        public string Type { get; set; }

                        /// <summary>
                        /// <para>The width of the logo area. Unit: pixels.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>106</para>
                        /// </summary>
                        [NameInMap("w")]
                        [Validation(Required=false)]
                        public float? W { get; set; }

                        /// <summary>
                        /// <para>The distance from the upper-left corner of the logo area to the y-axis, with the upper-left corner of the image as the coordinate origin. Unit: pixels.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>140</para>
                        /// </summary>
                        [NameInMap("x")]
                        [Validation(Required=false)]
                        public float? X { get; set; }

                        /// <summary>
                        /// <para>The distance from the upper-left corner of the logo area to the x-axis, with the upper-left corner of the image as the coordinate origin. Unit: pixels.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>68</para>
                        /// </summary>
                        [NameInMap("y")]
                        [Validation(Required=false)]
                        public float? Y { get; set; }

                    }

                    /// <summary>
                    /// <para>ocrData</para>
                    /// </summary>
                    [NameInMap("ocrData")]
                    [Validation(Required=false)]
                    public List<string> OcrData { get; set; }

                    /// <summary>
                    /// <para>The location information of the mini program code. This parameter is returned when the image contains a mini program code.</para>
                    /// </summary>
                    [NameInMap("programCodeData")]
                    [Validation(Required=false)]
                    public List<ImAuditResponseBodyImageResultsResultResultsProgramCodeData> ProgramCodeData { get; set; }
                    public class ImAuditResponseBodyImageResultsResultResultsProgramCodeData : TeaModel {
                        /// <summary>
                        /// <para>The height of the mini program code area. Unit: pixels.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>413.0</para>
                        /// </summary>
                        [NameInMap("h")]
                        [Validation(Required=false)]
                        public float? H { get; set; }

                        /// <summary>
                        /// <para>The width of the mini program code area. Unit: pixels.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>402.0</para>
                        /// </summary>
                        [NameInMap("w")]
                        [Validation(Required=false)]
                        public float? W { get; set; }

                        /// <summary>
                        /// <para>The distance from the upper-left corner of the mini program code area to the y-axis, with the upper-left corner of the image as the coordinate origin. Unit: pixels.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>11.0</para>
                        /// </summary>
                        [NameInMap("x")]
                        [Validation(Required=false)]
                        public float? X { get; set; }

                        /// <summary>
                        /// <para>The distance from the upper-left corner of the mini program code area to the x-axis, with the upper-left corner of the image as the coordinate origin. Unit: pixels.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>0.0</para>
                        /// </summary>
                        [NameInMap("y")]
                        [Validation(Required=false)]
                        public float? Y { get; set; }

                    }

                    /// <summary>
                    /// <para>The text information contained in all QR codes in the image. This parameter is returned when the image contains QR codes.</para>
                    /// </summary>
                    [NameInMap("qrcodeData")]
                    [Validation(Required=false)]
                    public List<string> QrcodeData { get; set; }

                    /// <summary>
                    /// <para>The coordinate information of the QR codes recognized in the image.</para>
                    /// </summary>
                    [NameInMap("qrcodeLocations")]
                    [Validation(Required=false)]
                    public List<ImAuditResponseBodyImageResultsResultResultsQrcodeLocations> QrcodeLocations { get; set; }
                    public class ImAuditResponseBodyImageResultsResultResultsQrcodeLocations : TeaModel {
                        /// <summary>
                        /// <para>The height of the QR code area. Unit: pixels.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>413.0</para>
                        /// </summary>
                        [NameInMap("h")]
                        [Validation(Required=false)]
                        public float? H { get; set; }

                        /// <summary>
                        /// <para>The recognized QR code link.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para><a href="http://xxx">http://xxx</a></para>
                        /// </summary>
                        [NameInMap("qrcode")]
                        [Validation(Required=false)]
                        public string Qrcode { get; set; }

                        /// <summary>
                        /// <para>The width of the QR code area. Unit: pixels.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>402.0</para>
                        /// </summary>
                        [NameInMap("w")]
                        [Validation(Required=false)]
                        public float? W { get; set; }

                        /// <summary>
                        /// <para>The distance from the upper-left corner of the QR code area to the y-axis, with the upper-left corner of the image as the coordinate origin. Unit: pixels.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>11</para>
                        /// </summary>
                        [NameInMap("x")]
                        [Validation(Required=false)]
                        public float? X { get; set; }

                        /// <summary>
                        /// <para>The distance from the upper-left corner of the QR code area to the x-axis, with the upper-left corner of the image as the coordinate origin. Unit: pixels.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>0</para>
                        /// </summary>
                        [NameInMap("y")]
                        [Validation(Required=false)]
                        public float? Y { get; set; }

                    }

                    /// <summary>
                    /// <para>The recognized terrorist and political content information. This parameter is returned when the image contains terrorist or political content.</para>
                    /// </summary>
                    [NameInMap("sfaceData")]
                    [Validation(Required=false)]
                    public List<ImAuditResponseBodyImageResultsResultResultsSfaceData> SfaceData { get; set; }
                    public class ImAuditResponseBodyImageResultsResultResultsSfaceData : TeaModel {
                        /// <summary>
                        /// <para>The recognized face information.</para>
                        /// </summary>
                        [NameInMap("faces")]
                        [Validation(Required=false)]
                        public List<ImAuditResponseBodyImageResultsResultResultsSfaceDataFaces> Faces { get; set; }
                        public class ImAuditResponseBodyImageResultsResultResultsSfaceDataFaces : TeaModel {
                            /// <summary>
                            /// <para>The face ID. The value is a string.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>AliFace_0001234</para>
                            /// </summary>
                            [NameInMap("idid")]
                            [Validation(Required=false)]
                            public string Idid { get; set; }

                            /// <summary>
                            /// <para>The name of the similar person. The value is a string.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>Matched person name</para>
                            /// </summary>
                            [NameInMap("name")]
                            [Validation(Required=false)]
                            public string Name { get; set; }

                            /// <summary>
                            /// <para>The confidence score. The value is a floating-point number. Valid values: 0 to 100. A value of 0 indicates the lowest confidence, and a value of 100 indicates the highest confidence. A higher confidence score indicates a higher credibility of the person recognition result.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>91.54</para>
                            /// </summary>
                            [NameInMap("re")]
                            [Validation(Required=false)]
                            public float? Re { get; set; }

                        }

                        /// <summary>
                        /// <para>The height of the face area. Unit: pixels.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>121</para>
                        /// </summary>
                        [NameInMap("h")]
                        [Validation(Required=false)]
                        public float? H { get; set; }

                        /// <summary>
                        /// <para>The width of the face area. Unit: pixels.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>47</para>
                        /// </summary>
                        [NameInMap("w")]
                        [Validation(Required=false)]
                        public float? W { get; set; }

                        /// <summary>
                        /// <para>The distance from the upper-left corner of the face area to the y-axis, with the upper-left corner of the image as the coordinate origin. Unit: pixels.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>49</para>
                        /// </summary>
                        [NameInMap("x")]
                        [Validation(Required=false)]
                        public float? X { get; set; }

                        /// <summary>
                        /// <para>The distance from the upper-left corner of the face area to the y-axis, with the upper-left corner of the image as the coordinate origin. Unit: pixels.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>39</para>
                        /// </summary>
                        [NameInMap("y")]
                        [Validation(Required=false)]
                        public float? Y { get; set; }

                    }

                }

                /// <summary>
                /// <para>The ID of the moderation task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>img4wlJcb7p4wH4lAP3111111-12****</para>
                /// </summary>
                [NameInMap("taskId")]
                [Validation(Required=false)]
                public string TaskId { get; set; }

                /// <summary>
                /// <para>The URL of the moderated object.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://example.com/example-****.jpg">http://example.com/example-****.jpg</a></para>
                /// </summary>
                [NameInMap("url")]
                [Validation(Required=false)]
                public string Url { get; set; }

            }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5210DBB0-E327-4D45-ADBC-0B83C8793421</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the queries per second (QPS) limit for text moderation is exceeded. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The limit is exceeded.</description></item>
        /// <item><description>false: The limit is not exceeded.
        /// The default QPS limit for text moderation is 5.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("TextQuotaExceed")]
        [Validation(Required=false)]
        public bool? TextQuotaExceed { get; set; }

        /// <summary>
        /// <para>The text moderation results. If the call is successful (code=200), the results contain one or more elements. For more information about the parameters, see <a href="https://help.aliyun.com/document_detail/268644.html">Return data of the image and text moderation API</a>.</para>
        /// </summary>
        [NameInMap("TextResults")]
        [Validation(Required=false)]
        public ImAuditResponseBodyTextResults TextResults { get; set; }
        public class ImAuditResponseBodyTextResults : TeaModel {
            /// <summary>
            /// <para>The text moderation results.</para>
            /// </summary>
            [NameInMap("result")]
            [Validation(Required=false)]
            public List<ImAuditResponseBodyTextResultsResult> Result { get; set; }
            public class ImAuditResponseBodyTextResultsResult : TeaModel {
                /// <summary>
                /// <para>The error code, which is the same as the HTTP status code. For more information, see <a href="https://help.aliyun.com/document_detail/29254.html">Error codes</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>200</para>
                /// </summary>
                [NameInMap("code")]
                [Validation(Required=false)]
                public long? Code { get; set; }

                /// <summary>
                /// <para>The moderated text, which corresponds to the text to be moderated in the request.</para>
                /// 
                /// <b>Example:</b>
                /// <para>This is a test text.</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The sequence number of the text.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cfd33235-71a4-468b-8137-a5ffe323****</para>
                /// </summary>
                [NameInMap("dataId")]
                [Validation(Required=false)]
                public string DataId { get; set; }

                /// <summary>
                /// <para>The response message of the request.</para>
                /// 
                /// <b>Example:</b>
                /// <para>OK</para>
                /// </summary>
                [NameInMap("msg")]
                [Validation(Required=false)]
                public string Msg { get; set; }

                /// <summary>
                /// <para>The returned results. If the call is successful (code=200), the results contain one or more elements. Each element is a struct.</para>
                /// </summary>
                [NameInMap("results")]
                [Validation(Required=false)]
                public List<ImAuditResponseBodyTextResultsResultResults> Results { get; set; }
                public class ImAuditResponseBodyTextResultsResultResults : TeaModel {
                    /// <summary>
                    /// <para>The hit risk information. A single piece of text may hit multiple risk details.</para>
                    /// </summary>
                    [NameInMap("details")]
                    [Validation(Required=false)]
                    public List<ImAuditResponseBodyTextResultsResultResultsDetails> Details { get; set; }
                    public class ImAuditResponseBodyTextResultsResultResultsDetails : TeaModel {
                        /// <summary>
                        /// <para>The category of the risk hit by the text. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para>spam: spam.</para>
                        /// </description></item>
                        /// <item><description><para>ad: ad.</para>
                        /// </description></item>
                        /// <item><description><para>politics: political content.</para>
                        /// </description></item>
                        /// <item><description><para>terrorism: terrorist content.</para>
                        /// </description></item>
                        /// <item><description><para>abuse: abusive content.</para>
                        /// </description></item>
                        /// <item><description><para>porn: pornographic content.</para>
                        /// </description></item>
                        /// <item><description><para>flood: flood.</para>
                        /// </description></item>
                        /// <item><description><para>contraband: contraband.</para>
                        /// </description></item>
                        /// <item><description><para>meaningless: meaningless content.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>porn</para>
                        /// </summary>
                        [NameInMap("Label")]
                        [Validation(Required=false)]
                        public string Label { get; set; }

                        /// <summary>
                        /// <para>The context information of the hit risk.</para>
                        /// </summary>
                        [NameInMap("contexts")]
                        [Validation(Required=false)]
                        public List<ImAuditResponseBodyTextResultsResultResultsDetailsContexts> Contexts { get; set; }
                        public class ImAuditResponseBodyTextResultsResultResultsDetailsContexts : TeaModel {
                            /// <summary>
                            /// <para>The risk keyword hit by the moderated text. This parameter is returned if a keyword is hit. If an algorithm model is hit, this parameter is not returned.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>Door-to-door service</para>
                            /// </summary>
                            [NameInMap("context")]
                            [Validation(Required=false)]
                            public string Context { get; set; }

                            /// <summary>
                            /// <para>The code of the custom text library. This parameter is returned only when your custom text library is hit. The value is the text library code returned by the system after the risk text library is created.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>123456</para>
                            /// </summary>
                            [NameInMap("libCode")]
                            [Validation(Required=false)]
                            public string LibCode { get; set; }

                            /// <summary>
                            /// <para>The name of the custom text library. This parameter is returned only when a custom text library is hit. The value is the name specified when the text library is created.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>Your custom dictionary name.</para>
                            /// </summary>
                            [NameInMap("libName")]
                            [Validation(Required=false)]
                            public string LibName { get; set; }

                            /// <summary>
                            /// <para>The position of the keyword in the original text. This parameter is returned if a keyword is hit.</para>
                            /// </summary>
                            [NameInMap("positions")]
                            [Validation(Required=false)]
                            public List<string> Positions { get; set; }

                            /// <summary>
                            /// <para>The type of the behavior rule. This parameter is returned only when a behavior rule is hit. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>user_id</description></item>
                            /// <item><description>ip</description></item>
                            /// <item><description>umid</description></item>
                            /// <item><description>content</description></item>
                            /// <item><description>similar_content</description></item>
                            /// <item><description>imei</description></item>
                            /// <item><description>imsi</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>ip</para>
                            /// </summary>
                            [NameInMap("ruleType")]
                            [Validation(Required=false)]
                            public string RuleType { get; set; }

                        }

                    }

                    /// <summary>
                    /// <para>The category of the text spam detection result. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para>normal: Normal text.</para>
                    /// </description></item>
                    /// <item><description><para>spam: Spam.</para>
                    /// </description></item>
                    /// <item><description><para>ad: Advertising.</para>
                    /// </description></item>
                    /// <item><description><para>politics: Political content.</para>
                    /// </description></item>
                    /// <item><description><para>terrorism: Terrorism.</para>
                    /// </description></item>
                    /// <item><description><para>abuse: Abuse.</para>
                    /// </description></item>
                    /// <item><description><para>porn: Pornography.</para>
                    /// </description></item>
                    /// <item><description><para>flood: Flooding.</para>
                    /// </description></item>
                    /// <item><description><para>contraband: Contraband.</para>
                    /// </description></item>
                    /// <item><description><para>meaningless: Meaningless content.</para>
                    /// </description></item>
                    /// <item><description><para>customized: Custom (for example, matched a custom keyword).</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>porn</para>
                    /// </summary>
                    [NameInMap("label")]
                    [Validation(Required=false)]
                    public string Label { get; set; }

                    /// <summary>
                    /// <para>The confidence level score. Valid values: 0 (lowest confidence level) to 100 (highest confidence level). If suggestion is pass, a higher confidence level indicates a higher probability that the content is normal. If suggestion is review or block, a lower confidence level indicates a higher probability of a content violation.</para>
                    /// <remarks>
                    /// <para>This value is for reference only. We strongly recommend that you do not use it in your business. Refer to the suggestion and label (or sublabel returned by some operations) results to determine whether there is a content violation.</para>
                    /// </remarks>
                    /// 
                    /// <b>Example:</b>
                    /// <para>99.90</para>
                    /// </summary>
                    [NameInMap("rate")]
                    [Validation(Required=false)]
                    public double? Rate { get; set; }

                    /// <summary>
                    /// <para>The detection scenario.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>antispam</para>
                    /// </summary>
                    [NameInMap("scene")]
                    [Validation(Required=false)]
                    public string Scene { get; set; }

                    /// <summary>
                    /// <para>The recommended What to do next to execute. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para>pass: The text is normal and can be directly allowed.</para>
                    /// </description></item>
                    /// <item><description><para>review: The text requires further manual review.</para>
                    /// </description></item>
                    /// <item><description><para>block: The text is non-compliant and can be directly deleted or restricted from public access.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>block</para>
                    /// </summary>
                    [NameInMap("suggestion")]
                    [Validation(Required=false)]
                    public string Suggestion { get; set; }

                }

                /// <summary>
                /// <para>The ID of the moderation task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>txt6HB8NQoEbU@5fosnj2xVEM-1t****</para>
                /// </summary>
                [NameInMap("taskId")]
                [Validation(Required=false)]
                public string TaskId { get; set; }

            }

        }

    }

}
