// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class UpdateTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The template configuration. For more information, see <a href="https://help.aliyun.com/document_detail/456193.html">Common template configuration details</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;VideoTracks&quot;: [
        ///         {
        ///             &quot;VideoTrackClips&quot;: [
        ///                 {
        ///                     &quot;Sys_Type&quot; : &quot;ArrayItems&quot;,
        ///                     &quot;Sys_ArrayObject&quot; : &quot;$VideoArray&quot;,
        ///                     &quot;Sys_Template&quot; : {
        ///                         &quot;MediaId&quot; : &quot;$MediaId&quot;
        ///                     }
        ///                 }
        ///             ]
        ///         }
        ///     ]
        /// }</para>
        /// </summary>
        [NameInMap("Config")]
        [Validation(Required=false)]
        public string Config { get; set; }

        /// <summary>
        /// <para>The URL of the template cover.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://example-bucket.oss-cn-shanghai.aliyuncs.com/cover.jpg">http://example-bucket.oss-cn-shanghai.aliyuncs.com/cover.jpg</a></para>
        /// </summary>
        [NameInMap("CoverUrl")]
        [Validation(Required=false)]
        public string CoverUrl { get; set; }

        /// <summary>
        /// <para>The name of the cloud editing template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Cloud Clip Template 1</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The ID of the preview video media asset.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1ae320b48fb04483915d4f2cd8ac****</para>
        /// </summary>
        [NameInMap("PreviewMedia")]
        [Validation(Required=false)]
        public string PreviewMedia { get; set; }

        /// <summary>
        /// <para>The media assets associated with the template, used by the common template editor.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;video&quot;:[&quot;f64c6acc840247edb6b12f575c66****&quot;,&quot;9675dcf040ba4525bb037c29d156****&quot;],&quot;audio&quot;:[&quot;62a54019d9114009a5ae9bcfd70b****&quot;],&quot;image&quot;:[&quot;743ffbeb7e004c758cdc1fb34c04****&quot;]}</para>
        /// </summary>
        [NameInMap("RelatedMediaids")]
        [Validation(Required=false)]
        public string RelatedMediaids { get; set; }

        /// <summary>
        /// <para>The update source. Default value: OpenAPI. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>AliyunConsole: Created through the Alibaba Cloud Management Console.</description></item>
        /// <item><description>OpenAPI: Created through OpenAPI.</description></item>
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
        /// <item><description>Processing: Analyzing the advanced template.</description></item>
        /// <item><description>UploadFailed: Upload failed.</description></item>
        /// <item><description>ProcessFailed: Advanced template analysis failed.</description></item>
        /// </list>
        /// <remarks>
        /// <para>After an advanced template is created, it requires analysis time and its status is Processing. The template is unavailable during this period and can only be used when its status changes to Available. The analysis time depends on the template file size and typically ranges from 10 seconds to 5 minutes.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Available</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The ID of the cloud editing template. You can obtain the ID from the <a href="https://ice.console.aliyun.com/production/template/list/common">Intelligent Media Services console</a> or the response parameters of the <a href="https://help.aliyun.com/document_detail/441161.html">CreateTemplate</a> operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>23923ec3318f4c359e42e1e5b296****</para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public string TemplateId { get; set; }

    }

}
