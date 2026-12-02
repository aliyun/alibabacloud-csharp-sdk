// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class QuerySmsAuthorizationLetterResponseBody : TeaModel {
        /// <summary>
        /// <para>The detailed information about access denial. This field is returned only when RAM authentication fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The status code of the request.</para>
        /// <list type="bullet">
        /// <item><description>If OK is returned, the request is successful.</description></item>
        /// <item><description>For other error codes, see the error codes in this topic or <a href="https://help.aliyun.com/document_detail/101346.html">API error codes</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The authorization letter information.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<QuerySmsAuthorizationLetterResponseBodyData> Data { get; set; }
        public class QuerySmsAuthorizationLetterResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The authorizing party.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Cainiao Network Technology Co., Ltd</para>
            /// </summary>
            [NameInMap("Authorization")]
            [Validation(Required=false)]
            public string Authorization { get; set; }

            /// <summary>
            /// <para>The validity period of the authorization letter. Format: YYYY-MM-DD~YYYY-MM-DD.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2023-01-01~2026-01-01</para>
            /// </summary>
            [NameInMap("AuthorizationLetterExpDate")]
            [Validation(Required=false)]
            public string AuthorizationLetterExpDate { get; set; }

            /// <summary>
            /// <para>The authorization letter ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10000******</para>
            /// </summary>
            [NameInMap("AuthorizationLetterId")]
            [Validation(Required=false)]
            public long? AuthorizationLetterId { get; set; }

            /// <summary>
            /// <para>The name of the authorization letter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Cainiao Company Authorization Letter</para>
            /// </summary>
            [NameInMap("AuthorizationLetterName")]
            [Validation(Required=false)]
            public string AuthorizationLetterName { get; set; }

            /// <summary>
            /// <para>The file URL of the authorization letter.</para>
            /// </summary>
            [NameInMap("AuthorizationLetterPic")]
            [Validation(Required=false)]
            public string AuthorizationLetterPic { get; set; }

            /// <summary>
            /// <para>The unified social credit code of the authorizing party.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9****************A</para>
            /// </summary>
            [NameInMap("OrganizationCode")]
            [Validation(Required=false)]
            public string OrganizationCode { get; set; }

            /// <summary>
            /// <para>The authorized proxy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Alipay (China) Network Technology Co., Ltd</para>
            /// </summary>
            [NameInMap("ProxyAuthorization")]
            [Validation(Required=false)]
            public string ProxyAuthorization { get; set; }

            /// <summary>
            /// <para>The authorized signature scope. Multiple signatures are separated by enumeration commas (、).</para>
            /// 
            /// <b>Example:</b>
            /// <para>Cainiao Network, Cainiao Station, Cainiao Guoguo</para>
            /// </summary>
            [NameInMap("SignScope")]
            [Validation(Required=false)]
            public string SignScope { get; set; }

            /// <summary>
            /// <para>The status of the authorization letter, which is related to the signature review status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>INT</b>: Pending review. The authorization letter is created and enters the review process after you submit a signature application.</description></item>
            /// <item><description><b>PASSED</b>: Approved. When a signature in the authorized signature scope of the authorization letter is approved, the status of the authorization letter changes to PASSED.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PASSED</para>
            /// </summary>
            [NameInMap("State")]
            [Validation(Required=false)]
            public string State { get; set; }

            /// <summary>
            /// <para>The availability status of the authorization letter, which is related to the validity period of the authorization letter. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>VALID</b>: Available. The authorization letter is within its validity period.</description></item>
            /// <item><description><b>INVALID</b>: Unavailable. The authorization letter has expired.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>VALID</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The description of the status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the request, which is a unique identifier generated by Alibaba Cloud for the request. You can use this ID to troubleshoot and locate issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>25D5AFDE-8EBC-132E-8909-1FDC071D</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the API call is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The call is successful.</description></item>
        /// <item><description><b>false</b>: The call fails.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
