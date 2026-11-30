// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class AddTemplateRequest : TeaModel {
        /// <summary>
        /// <list type="bullet">
        /// <item><description>The Config of a common template is an encapsulation based on the cloud editing timeline. A custom template Config provides more flexibility. If you have specific requirements, familiarize yourself with the Config structure and customize the template. For more information, see <a href="https://help.aliyun.com/document_detail/456193.html">Config details for common templates</a>.</description></item>
        /// <item><description>For more template Config examples, see <a href="https://help.aliyun.com/document_detail/451634.html">Common Config examples for common templates</a>.</description></item>
        /// <item><description>For the Config configuration of a one-click video generation template, see <a href="https://help.aliyun.com/document_detail/2878274.html">Metric description of configuration parameters for one-click video generation templates</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>See Config documentation</para>
        /// </summary>
        [NameInMap("Config")]
        [Validation(Required=false)]
        public string Config { get; set; }

        /// <summary>
        /// <para>The template cover.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://example-bucket.oss-cn-shanghai.aliyuncs.com/cover.jpg">http://example-bucket.oss-cn-shanghai.aliyuncs.com/cover.jpg</a></para>
        /// </summary>
        [NameInMap("CoverUrl")]
        [Validation(Required=false)]
        public string CoverUrl { get; set; }

        /// <summary>
        /// <para>The custom template name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TemplateName</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The media ID of the template preview video.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>01bf24bf41c78b2754cb3187</b></b></para>
        /// </summary>
        [NameInMap("PreviewMedia")]
        [Validation(Required=false)]
        public string PreviewMedia { get; set; }

        /// <summary>
        /// <para>The materials associated with the template, used by the common template editor.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;video&quot;:[&quot;1805a0c6ca544fb395a06ca683619655&quot;]}</para>
        /// </summary>
        [NameInMap("RelatedMediaids")]
        [Validation(Required=false)]
        public string RelatedMediaids { get; set; }

        /// <summary>
        /// <para>The template creation source. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>OpenAPI: Created through OpenAPI.</description></item>
        /// <item><description>AliyunConsole: Created in the Alibaba Cloud Management Console.</description></item>
        /// <item><description>WebSDK: Created through WebSDK.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OpenAPI</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>The template status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Available: Normal.</description></item>
        /// <item><description>Created: Created but unavailable.</description></item>
        /// <item><description>Uploading: Uploading.</description></item>
        /// <item><description>Processing: The advanced template is being analyzed.</description></item>
        /// <item><description>UploadFailed: Upload failed.</description></item>
        /// <item><description>ProcessFailed: Advanced template analysis failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Available</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The templatetype. Valid values:  </para>
        /// <list type="bullet">
        /// <item><description>Timeline: common template. Created based on the timeline of a video clip project, where multiple materials are spliced across multiple layers. It supports effects such as text-and-image-to-video conversion, photo albums, opening and ending credits, and default watermarks.</description></item>
        /// <item><description>VETemplate: advanced template. Created based on Adobe After Effects (AE) effects to achieve advanced media effects with complex animation styles.</description></item>
        /// <item><description>BatchEditing: one-click video generation template. Supports configuring parameters such as sticker watermarks, background music, background images, voiceover subtitle styles, title subtitle styles, and output resolution. These parameters are automatically applied when a one-click video generation node is committed.</description></item>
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
