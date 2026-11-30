// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth20190307.Models
{
    public class Id3MetaVerifyPROResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code. A value of <b>200</b> indicates that the API call is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The message returned for the API call.</para>
        /// <remarks>
        /// <para>Notice: This parameter only indicates whether an exception occurs during the API call.</para>
        /// </remarks>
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
        /// <para>2FA2C773-47DB-4156-B1EE-5B047321A939</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The returned result.</para>
        /// </summary>
        [NameInMap("ResultObject")]
        [Validation(Required=false)]
        public Id3MetaVerifyPROResponseBodyResultObject ResultObject { get; set; }
        public class Id3MetaVerifyPROResponseBodyResultObject : TeaModel {
            /// <summary>
            /// <para>The verification result from the authoritative source. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: Consistent (billed).</description></item>
            /// <item><description><b>2</b>: Inconsistent (billed).</description></item>
            /// <item><description><b>3</b>: No record found (not billed).</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("BizCode")]
            [Validation(Required=false)]
            public string BizCode { get; set; }

            /// <summary>
            /// <list type="bullet">
            /// <item><description><para><b>verifyScore</b>: The face comparison score. Valid values: 0 to 1000. A higher score indicates a higher probability that the faces belong to the same person. A score of 700.0 or higher confirms that the faces belong to the same person.</para>
            /// </description></item>
            /// <item><description><para><b>faceAttack</b>: Returned when liveness detection is enabled. This value does not affect the verification result.</para>
            /// </description></item>
            /// <item><description><para><b>invokeChannel</b>: The identifier of the actual invocation channel. Valid values:
            /// 1: Authoritative source. 0: Comprehensive source.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///  &quot;verifyScore&quot;: 810.28,
            /// &quot;faceAttack&quot;:&quot;N&quot;,
            /// &quot;invokeChannel&quot;: 1
            /// }</para>
            /// </summary>
            [NameInMap("FaceDetail")]
            [Validation(Required=false)]
            public string FaceDetail { get; set; }

            /// <summary>
            /// <para>Indicates whether the whitelist is hit. Valid value: <b>Y</b>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Y</para>
            /// </summary>
            [NameInMap("HitWhitelist")]
            [Validation(Required=false)]
            public string HitWhitelist { get; set; }

            /// <summary>
            /// <para>The verification details from the authoritative source. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>101</b>: Authentication passed.</para>
            /// </description></item>
            /// <item><description><para><b>201</b>: Authentication failed. The name does not match the ID card number.</para>
            /// </description></item>
            /// <item><description><para><b>202</b>: Authentication failed. The person is suspected to be the ID owner.</para>
            /// </description></item>
            /// <item><description><para><b>203</b>: Authentication failed. No photo is found in the database.</para>
            /// </description></item>
            /// <item><description><para><b>204</b>: Authentication failed. The faces do not belong to the same person.</para>
            /// </description></item>
            /// <item><description><para><b>205</b>: Authentication failed. Image modeling for the image to be compared failed.</para>
            /// </description></item>
            /// <item><description><para><b>206</b>: Authentication failed. The image format is incorrect.</para>
            /// </description></item>
            /// <item><description><para><b>207</b>: Authentication failed. The uploaded image is too small. Upload another image.</para>
            /// </description></item>
            /// <item><description><para><b>208</b>: Authentication failed. The quality of the uploaded face photo is poor. Upload another photo.</para>
            /// </description></item>
            /// <item><description><para><b>301</b>: No record found. The ID card number does not exist in the database.</para>
            /// </description></item>
            /// <item><description><para><b>302</b>: No record found. Verification cannot be performed.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>101</para>
            /// </summary>
            [NameInMap("SubCode")]
            [Validation(Required=false)]
            public string SubCode { get; set; }

        }

    }

}
