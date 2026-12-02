// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class GetSmsTemplateListResponseBody : TeaModel {
        /// <summary>
        /// <para>The details about the access denial. This field is returned only when a RAM permission verification fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The request status code. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>OK: The request was successful.</description></item>
        /// <item><description>For other error codes, refer to the <b>Error codes</b> section of this topic or <a href="https://help.aliyun.com/document_detail/101346.html">API error codes</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>SampleValueSampleValue</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetSmsTemplateListResponseBodyData Data { get; set; }
        public class GetSmsTemplateListResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of data that meets the filter conditions.</para>
            /// </summary>
            [NameInMap("List")]
            [Validation(Required=false)]
            public List<GetSmsTemplateListResponseBodyDataList> List { get; set; }
            public class GetSmsTemplateListResponseBodyDataList : TeaModel {
                /// <summary>
                /// <para>The template audit status.</para>
                /// 
                /// <b>Example:</b>
                /// <para>88</para>
                /// </summary>
                [NameInMap("AuditStatus")]
                [Validation(Required=false)]
                public long? AuditStatus { get; set; }

                /// <summary>
                /// <para>The creation time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SampleValue</para>
                /// </summary>
                [NameInMap("GmtCreate")]
                [Validation(Required=false)]
                public string GmtCreate { get; set; }

                /// <summary>
                /// <para>The signature.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SampleValueSampleValue</para>
                /// </summary>
                [NameInMap("SignName")]
                [Validation(Required=false)]
                public string SignName { get; set; }

                /// <summary>
                /// <para>The template code.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SampleValueSampleValueSampleValue</para>
                /// </summary>
                [NameInMap("TemplateCode")]
                [Validation(Required=false)]
                public string TemplateCode { get; set; }

                /// <summary>
                /// <para>The template content.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SampleValueSampleValueSampleValue</para>
                /// </summary>
                [NameInMap("TemplateContent")]
                [Validation(Required=false)]
                public string TemplateContent { get; set; }

                /// <summary>
                /// <para>The template name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SampleValue</para>
                /// </summary>
                [NameInMap("TemplateName")]
                [Validation(Required=false)]
                public string TemplateName { get; set; }

                /// <summary>
                /// <para>The template tag.</para>
                /// </summary>
                [NameInMap("TemplateTag")]
                [Validation(Required=false)]
                public List<GetSmsTemplateListResponseBodyDataListTemplateTag> TemplateTag { get; set; }
                public class GetSmsTemplateListResponseBodyDataListTemplateTag : TeaModel {
                    /// <summary>
                    /// <para>The tag key.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SampleValue</para>
                    /// </summary>
                    [NameInMap("TagKey")]
                    [Validation(Required=false)]
                    public string TagKey { get; set; }

                    /// <summary>
                    /// <para>The tag value.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SampleValueSampleValue</para>
                    /// </summary>
                    [NameInMap("TagValue")]
                    [Validation(Required=false)]
                    public string TagValue { get; set; }

                }

                /// <summary>
                /// <para>The templatetype.</para>
                /// 
                /// <b>Example:</b>
                /// <para>43</para>
                /// </summary>
                [NameInMap("TemplateType")]
                [Validation(Required=false)]
                public long? TemplateType { get; set; }

                /// <summary>
                /// <para>The list of template usable statuses.</para>
                /// </summary>
                [NameInMap("UsableStateList")]
                [Validation(Required=false)]
                public List<string> UsableStateList { get; set; }

                /// <summary>
                /// <para>The ticket ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SampleValueSampleValue</para>
                /// </summary>
                [NameInMap("WorkOrderId")]
                [Validation(Required=false)]
                public string WorkOrderId { get; set; }

            }

            /// <summary>
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>97</para>
            /// </summary>
            [NameInMap("PageNo")]
            [Validation(Required=false)]
            public long? PageNo { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>78</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public long? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>64</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public long? Total { get; set; }

        }

        /// <summary>
        /// <para>The error message. This field is returned only when an error occurs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SampleValueSampleValue</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID. Alibaba Cloud generates a unique identifier for each request. You can use the request ID to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SampleValue</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the API call was successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b>: The call was successful.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: The call failed.</para>
        /// </description></item>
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
