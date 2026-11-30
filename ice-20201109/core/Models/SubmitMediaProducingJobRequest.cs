// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class SubmitMediaProducingJobRequest : TeaModel {
        /// <summary>
        /// <para>Ensures the idempotence of the request. You can generate a parameter value from your client to ensure that the parameter value is unique across different requests. ClientToken only supports ASCII characters and cannot exceed 64 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>12e8864746a0a398</b></b></para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The material parameters corresponding to the template, in JSON format. When TemplateId is not empty, ClipsParam cannot be empty. For the specific format, see <a href="https://help.aliyun.com/document_detail/445399.html">Create and use common templates</a> and <a href="https://help.aliyun.com/document_detail/445389.html">Create and use advanced templates</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>See the template usage documentation</para>
        /// </summary>
        [NameInMap("ClipsParam")]
        [Validation(Required=false)]
        public string ClipsParam { get; set; }

        /// <summary>
        /// <para>The editing and producing parameters. For configuration details, see <a href="~~357745#section-8a4-pb2-hkv~~">EditingProduceConfig parameter details</a>.</para>
        /// <remarks>
        /// <para>If no cover image is configured in EditingProduceConfig, the first frame of the video is used as the cover by default.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description><para>AutoRegisterInputVodMedia: specifies whether to automatically register the VOD media assets in your timeline to IMS. Default value: true.</para>
        /// </description></item>
        /// <item><description><para>OutputWebmTransparentChannel: specifies whether to output the video with a transparent channel. Default value: false.</para>
        /// </description></item>
        /// <item><description><para>CoverConfig: the custom cover image parameters.</para>
        /// </description></item>
        /// <item><description><para>...</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///       &quot;AutoRegisterInputVodMedia&quot;: &quot;true&quot;,
        ///       &quot;OutputWebmTransparentChannel&quot;: &quot;true&quot;
        /// }</para>
        /// </summary>
        [NameInMap("EditingProduceConfig")]
        [Validation(Required=false)]
        public string EditingProduceConfig { get; set; }

        /// <summary>
        /// <para>The metadata of the produced video, in JSON format. For the specific structure definition, see <a href="~~357745#97ff26d0e3c28~~">MediaMetadata</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///       &quot;Title&quot;:&quot;test-title&quot;,
        ///       &quot;Tags&quot;:&quot;test-tags1,tags2&quot;
        /// }</para>
        /// </summary>
        [NameInMap("MediaMetadata")]
        [Validation(Required=false)]
        public string MediaMetadata { get; set; }

        /// <summary>
        /// <para>The target configuration of the output product, in JSON format. You can set the URL of the output product in OSS or the storage location in the VOD bucket.</para>
        /// <list type="bullet">
        /// <item><description>When the output is to OSS, the MediaURL parameter of the output target is required.</description></item>
        /// <item><description>When the output is to VOD, the StorageLocation and FileName parameters are required.</description></item>
        /// </list>
        /// <para><a href="~~357745#title-4j6-ve7-g31~~">OutputMediaConfig parameter examples</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;MediaURL&quot;:&quot;<a href="https://example-bucket.oss-cn-shanghai.aliyuncs.com/example.mp4%22%7D">https://example-bucket.oss-cn-shanghai.aliyuncs.com/example.mp4&quot;}</a></para>
        /// </summary>
        [NameInMap("OutputMediaConfig")]
        [Validation(Required=false)]
        public string OutputMediaConfig { get; set; }

        /// <summary>
        /// <para>The target type of the output product. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>oss-object: an OSS object in an Alibaba Cloud OSS bucket.</para>
        /// </description></item>
        /// <item><description><para>vod-media: a media asset in Alibaba Cloud VOD.</para>
        /// </description></item>
        /// <item><description><para>S3: output based on the S3 protocol.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>oss-object</para>
        /// </summary>
        [NameInMap("OutputMediaTarget")]
        [Validation(Required=false)]
        public string OutputMediaTarget { get; set; }

        /// <summary>
        /// <para>The ID of the editing project. You can call the <a href="https://help.aliyun.com/document_detail/441137.html">CreateEditingProject</a> operation to create an editing project and obtain the ProjectId parameter to submit an editing task.</para>
        /// <remarks>
        /// <para>Notice: You must specify one of the ProjectId, Timeline, and TemplateId parameters, and leave the other two parameters empty.</notice></para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>xxxxxfb2101cb318xxxxx</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public string ProjectId { get; set; }

        /// <summary>
        /// <para>The metadata information of the editing project, in JSON format. For the specific structure definition, see <a href="~~357745#title-yvp-81k-wff~~">ProjectMetadata</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Description&quot;:&quot;Edited video description&quot;,&quot;Title&quot;:&quot;Editing title test&quot;}</para>
        /// </summary>
        [NameInMap("ProjectMetadata")]
        [Validation(Required=false)]
        public string ProjectMetadata { get; set; }

        /// <summary>
        /// <para>The source of the editing and producing request. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>OpenAPI: direct API requests.</para>
        /// </description></item>
        /// <item><description><para>AliyunConsole: requests from the Alibaba Cloud Management Console.</para>
        /// </description></item>
        /// <item><description><para>WebSDK: requests from frontend pages integrated with WebSDK.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OPENAPI</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>The ID of the template. This parameter is used to quickly build a timeline with a low threshold. Video editing based on common templates and advanced templates is supported.</para>
        /// <list type="bullet">
        /// <item><description><para>When you use a template ID to submit a media editing and producing job, you must provide the ClipsParam parameter to flexibly adjust or replace materials in the template.</para>
        /// </description></item>
        /// <item><description><para>You can invoke the <a href="https://help.aliyun.com/document_detail/441164.html">GetTemplate</a> operation to obtain template information.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>Notice: You must specify one of the ProjectId, Timeline, and TemplateId parameters, and leave the other two parameters empty.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>96e8864746a0b6f3</b></b></para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public string TemplateId { get; set; }

        /// <summary>
        /// <para>The timeline of the cloud editing task. When you need to arrange materials and design special effects based on video ideas, you can manually construct the Timeline parameter.</para>
        /// <list type="bullet">
        /// <item><description>A timeline mainly includes three types of objects: tracks, materials, and effects. For more information, see <a href="https://help.aliyun.com/document_detail/198823.html">Timeline configurations</a>.</description></item>
        /// <item><description>For more timeline configuration examples, see <a href="https://help.aliyun.com/document_detail/2766669.html">Best practices</a>.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Notice: You must specify one of the ProjectId, Timeline, and TemplateId parameters, and leave the other two parameters empty.</notice></para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;VideoTracks&quot;:[{&quot;VideoTrackClips&quot;:[{&quot;MediaId&quot;:&quot;<b><b>4d7cf14dc7b83b0e801c</b></b>&quot;},{&quot;MediaId&quot;:&quot;<b><b>4d7cf14dc7b83b0e801c</b></b>&quot;}]}]}</para>
        /// </summary>
        [NameInMap("Timeline")]
        [Validation(Required=false)]
        public string Timeline { get; set; }

        /// <summary>
        /// <para>The custom settings, in JSON format. The maximum length is 512 bytes. <a href="https://help.aliyun.com/document_detail/451631.html">Task completion callback configurations</a> are supported. Parameters:</para>
        /// <list type="bullet">
        /// <item><description>NotifyAddress: the callback URL for task completion.</description></item>
        /// <item><description>RegisterMediaNotifyAddress: the callback URL for the completion of produced media asset analysis.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;NotifyAddress&quot;:&quot;<a href="https://xx.com/xx%22,%22RegisterMediaNotifyAddress%22:%22https://xxx.com/xx%22%7D">https://xx.com/xx&quot;,&quot;RegisterMediaNotifyAddress&quot;:&quot;https://xxx.com/xx&quot;}</a></para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
