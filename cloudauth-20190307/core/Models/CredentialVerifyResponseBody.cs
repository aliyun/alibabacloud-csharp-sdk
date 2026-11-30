// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth20190307.Models
{
    public class CredentialVerifyResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code. A value of 200 indicates success, and other values indicate failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D6163397-15C5-419C-9ACC-B7C83E0B4C10</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The returned result.</para>
        /// </summary>
        [NameInMap("ResultObject")]
        [Validation(Required=false)]
        public CredentialVerifyResponseBodyResultObject ResultObject { get; set; }
        public class CredentialVerifyResponseBodyResultObject : TeaModel {
            /// <summary>
            /// <para>The other information in JSON format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{</para>
            /// <para>&quot;sameBackgroundDetail&quot;: {</para>
            /// <para>// The request ID of the original image for the similar background</para>
            /// <para>&quot;originalRequestId&quot;: &quot;130A2C10-B9EE-4D84-88E3-5384FF03****&quot;;</para>
            /// <para>// The merchant ID of the original image request for the similar background</para>
            /// <para>&quot;originalMerchantId&quot;: &quot;xxxxxxxx&quot;</para>
            /// <para>}</para>
            /// <para>}</para>
            /// </summary>
            [NameInMap("MaterialInfo")]
            [Validation(Required=false)]
            public string MaterialInfo { get; set; }

            /// <summary>
            /// <para>The OCR result.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///    &quot;certNo&quot;:&quot;20216*********&quot;,
            ///   &quot;certType&quot;:&quot;Primary School Teacher Qualification&quot;,
            ///    &quot;gender&quot;:&quot;Male&quot;,
            ///    &quot;subject&quot;:&quot;Fine Arts&quot;,
            ///     &quot;name&quot;:&quot;Li**&quot;,
            ///     &quot;ext_info&quot;:&quot;{}&quot;,
            ///     &quot;birthDate&quot;:&quot;1998-07-28&quot;,
            ///     &quot;idNo&quot;:&quot;620************&quot;,
            ///     &quot;certOrg&quot;:&quot;&quot;
            /// }</para>
            /// </summary>
            [NameInMap("OcrInfo")]
            [Validation(Required=false)]
            public string OcrInfo { get; set; }

            /// <summary>
            /// <para>The risk result. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Low risk.</description></item>
            /// <item><description><b>1</b>: High risk.</description></item>
            /// <item><description><b><b>2</b></b>: Suspicious.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Result")]
            [Validation(Required=false)]
            public string Result { get; set; }

            /// <summary>
            /// <para>The map of risk scores.</para>
            /// </summary>
            [NameInMap("RiskScore")]
            [Validation(Required=false)]
            public Dictionary<string, string> RiskScore { get; set; }

            /// <summary>
            /// <para>The risk tags. Multiple tags are separated by commas (,). Valid values:</para>
            /// <list type="bullet">
            /// <item><description>PS: The image is photoshopped.</description></item>
            /// <item><description>SCREEN_PHOTO: The image is a photo of a screen.</description></item>
            /// <item><description>SCREENSHOT: The image is a screenshot.</description></item>
            /// <item><description>WATERMARK: The image contains a watermark.</description></item>
            /// <item><description>COLOR_PRINT: The image is a color print or copy.</description></item>
            /// <item><description>WEB_IMAGE: The image is a web image.</description></item>
            /// <item><description>SAME_FACE: The face is similar to another face.</description></item>
            /// <item><description>SAME_BACKGROUND: The background is similar to another background.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PS,SCREEN_PHOTO</para>
            /// </summary>
            [NameInMap("RiskTag")]
            [Validation(Required=false)]
            public string RiskTag { get; set; }

            /// <summary>
            /// <para>The authoritative verification details.</para>
            /// 
            /// <b>Example:</b>
            /// <para>**</para>
            /// </summary>
            [NameInMap("VerifyDetail")]
            [Validation(Required=false)]
            public string VerifyDetail { get; set; }

            /// <summary>
            /// <para>The authoritative verification result.</para>
            /// 
            /// <b>Example:</b>
            /// <list type="bullet">
            /// <item><description></description></item>
            /// </list>
            /// </summary>
            [NameInMap("VerifyResult")]
            [Validation(Required=false)]
            public string VerifyResult { get; set; }

            /// <summary>
            /// <para>The Qwen explanation.</para>
            /// </summary>
            [NameInMap("VlResult")]
            [Validation(Required=false)]
            public CredentialVerifyResponseBodyResultObjectVlResult VlResult { get; set; }
            public class CredentialVerifyResponseBodyResultObjectVlResult : TeaModel {
                /// <summary>
                /// <para>Indicates whether the Qwen explanation is successful. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Successful.</description></item>
                /// <item><description>false: Failed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Success")]
                [Validation(Required=false)]
                public bool? Success { get; set; }

                /// <summary>
                /// <para>The content of the Qwen explanation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;Does this image have obvious Photoshop features&quot;:0,&quot;Is the image a normal business photo&quot;:1,&quot;Does the image contain the words 58, Meituan, or Dianping&quot;:0,&quot;Does this image contain website information&quot;:0,&quot;Is the business scene in the image a hotel&quot;:0}</para>
                /// </summary>
                [NameInMap("VlContent")]
                [Validation(Required=false)]
                public string VlContent { get; set; }

            }

        }

    }

}
