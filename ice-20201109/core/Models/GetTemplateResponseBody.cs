// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class GetTemplateResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b><b>11-DB8D-4A9A-875B-275798</b></b></b></para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The template information.</para>
        /// </summary>
        [NameInMap("Template")]
        [Validation(Required=false)]
        public GetTemplateResponseBodyTemplate Template { get; set; }
        public class GetTemplateResponseBodyTemplate : TeaModel {
            /// <summary>
            /// <para>The ClipsParam parameter template for submitting a synthesis task. You can replace mediaId and text with actual parameters to submit the synthesis task. For usage methods, refer to:</para>
            /// <list type="bullet">
            /// <item><description><a href="https://help.aliyun.com/document_detail/445399.html">Create and use standard templates</a></description></item>
            /// <item><description><a href="https://help.aliyun.com/document_detail/445389.html">Create and use advanced templates</a></description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;Media1&quot;:&quot;mediaId&quot;,&quot;Text1&quot;:&quot;text&quot;}</para>
            /// </summary>
            [NameInMap("ClipsParam")]
            [Validation(Required=false)]
            public string ClipsParam { get; set; }

            /// <summary>
            /// <para>The template configuration.</para>
            /// <list type="bullet">
            /// <item><description>For standard template configuration, refer to <a href="https://help.aliyun.com/document_detail/456193.html">Timeline template configuration details</a>.</description></item>
            /// <item><description>For advanced template configuration, refer to <a href="https://help.aliyun.com/document_detail/445389.html">Create advanced templates</a>.</description></item>
            /// <item><description>For one-click video production template configuration, refer to <a href="https://help.aliyun.com/document_detail/2878274.html">One-click video production template configuration parameter description</a>.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Refer to Timeline template configuration details</para>
            /// </summary>
            [NameInMap("Config")]
            [Validation(Required=false)]
            public string Config { get; set; }

            /// <summary>
            /// <para>The cover URL.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://example-bucket.oss-cn-shanghai.aliyuncs.com/cover.jpg">http://example-bucket.oss-cn-shanghai.aliyuncs.com/cover.jpg</a></para>
            /// </summary>
            [NameInMap("CoverURL")]
            [Validation(Required=false)]
            public string CoverURL { get; set; }

            /// <summary>
            /// <para>The creation source. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>AliyunConsole    </description></item>
            /// <item><description>OpenAPI</description></item>
            /// <item><description>WebSDK</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>OpenAPI</para>
            /// </summary>
            [NameInMap("CreateSource")]
            [Validation(Required=false)]
            public string CreateSource { get; set; }

            /// <summary>
            /// <para>The creation time. The time is in the ISO 8601 format and uses UTC (ending with Z).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-12-26T04:11:10Z</para>
            /// </summary>
            [NameInMap("CreationTime")]
            [Validation(Required=false)]
            public string CreationTime { get; set; }

            /// <summary>
            /// <para>The modification source. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>AliyunConsole    </description></item>
            /// <item><description>OpenAPI</description></item>
            /// <item><description>WebSDK</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>OpenAPI</para>
            /// </summary>
            [NameInMap("ModifiedSource")]
            [Validation(Required=false)]
            public string ModifiedSource { get; set; }

            /// <summary>
            /// <para>The modification time. The time is in the ISO 8601 format and uses UTC (ending with Z).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-12-26T04:11:10Z</para>
            /// </summary>
            [NameInMap("ModifiedTime")]
            [Validation(Required=false)]
            public string ModifiedTime { get; set; }

            /// <summary>
            /// <para>The template name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Video watermark template</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The preview media asset.</para>
            /// 
            /// <b>Example:</b>
            /// <para><b><b>20b48fb04483915d4f2cd8ac</b></b></para>
            /// </summary>
            [NameInMap("PreviewMedia")]
            [Validation(Required=false)]
            public string PreviewMedia { get; set; }

            /// <summary>
            /// <para>The preview media asset status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Init (initial status: the source file is not ready)</description></item>
            /// <item><description>Preparing (the source file is being prepared, such as being uploaded or undergoing editing and synthesis)</description></item>
            /// <item><description>PrepareFail (the source file preparation failed, such as a failure to obtain the source file information)</description></item>
            /// <item><description>Normal (normal: the source file is ready)</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Normal</para>
            /// </summary>
            [NameInMap("PreviewMediaStatus")]
            [Validation(Required=false)]
            public string PreviewMediaStatus { get; set; }

            /// <summary>
            /// <para>The media assets associated with the template. Used by the standard template editor.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;video&quot;:[&quot;<b><b><b>c04f1d4a06996144cc1a</b></b></b>&quot;],&quot;audio&quot;:[&quot;<b><b><b>c04f1d4a06996144cc1a</b></b></b>&quot;],&quot;image&quot;:[&quot;<b><b><b>c04f1d4a06996144cc1a</b></b></b>&quot;]}</para>
            /// </summary>
            [NameInMap("RelatedMediaids")]
            [Validation(Required=false)]
            public string RelatedMediaids { get; set; }

            /// <summary>
            /// <para>The template status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Available</description></item>
            /// <item><description>Created</description></item>
            /// <item><description>Uploading</description></item>
            /// <item><description>Processing</description></item>
            /// <item><description>UploadFailed</description></item>
            /// <item><description>ProcessFailed</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Available</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The template ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para><b><b>20b48fb04483915d4f2cd8ac</b></b></para>
            /// </summary>
            [NameInMap("TemplateId")]
            [Validation(Required=false)]
            public string TemplateId { get; set; }

            /// <summary>
            /// <para>The templatetype. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Timeline: standard template</description></item>
            /// <item><description>VETemplate: advanced template</description></item>
            /// <item><description>BatchEditing: one-click video production template</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Timeline</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

    }

}
