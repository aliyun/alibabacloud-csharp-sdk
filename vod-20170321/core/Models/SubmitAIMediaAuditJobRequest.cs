// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Vod20170321.Models
{
    public class SubmitAIMediaAuditJobRequest : TeaModel {
        /// <summary>
        /// <para>The review engine. If this parameter is not specified, MTS review is used. If you set this parameter to <c>GreenEnhanced</c>, Alibaba Cloud Content Moderation Enhanced Edition is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>GreenEnhanced</para>
        /// </summary>
        [NameInMap("CensorProvider")]
        [Validation(Required=false)]
        public string CensorProvider { get; set; }

        /// <summary>
        /// <para>The configuration information of the review job.</para>
        /// <list type="bullet">
        /// <item><description>For other configuration items of the review job, only the ResourceType field is currently supported. This field is used to control the media file type, and you can adjust the review standards and rules for this type.</description></item>
        /// <item><description>To adjust the review standards and rules for ResourceType, submit a ticket for technical support. For more information about how to submit a ticket, refer to <a href="https://help.aliyun.com/document_detail/464625.html">Contact us</a>.</description></item>
        /// <item><description>ResourceType usage instructions: Only letters, digits, and underscores (_) are allowed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;ResourceType&quot;:&quot;****_movie&quot;}</para>
        /// </summary>
        [NameInMap("MediaAuditConfiguration")]
        [Validation(Required=false)]
        public string MediaAuditConfiguration { get; set; }

        /// <summary>
        /// <para>The audio or video ID. You can log on to the <a href="https://vod.console.aliyun.com">ApsaraVideo VOD console</a> and choose <b>Review Management</b> &gt; <b>Video Review</b> to view the audio or video ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>fe028d09441afffb138cd7ee****</para>
        /// </summary>
        [NameInMap("MediaId")]
        [Validation(Required=false)]
        public string MediaId { get; set; }

        /// <summary>
        /// <para>The media type. Currently, only <b>video</b> is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>video</para>
        /// </summary>
        [NameInMap("MediaType")]
        [Validation(Required=false)]
        public string MediaType { get; set; }

        /// <summary>
        /// <para>The custom review parameters passed to Alibaba Cloud Content Moderation Enhanced Edition. The value is a JSON string. You can use <c>dataId</c> to mark the business data to be reviewed. The system automatically populates file addresses such as <c>url</c> and <c>imageUrl</c>, and overwrites the passed values with the same names. If JSON parsing fails, the system ignores this parameter. For available fields, refer to the documentation of the selected review service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;dataId&quot;:&quot;media-audit-001&quot;}</para>
        /// </summary>
        [NameInMap("ServiceParameters")]
        [Validation(Required=false)]
        public string ServiceParameters { get; set; }

        /// <summary>
        /// <para>The ID of the AI template. You can obtain the ID by using one of the following methods:</para>
        /// <list type="bullet">
        /// <item><description>When you call the <a href="https://help.aliyun.com/document_detail/102930.html">Add an AI template</a> operation to add an AI template, the AI template ID is the value of the TemplateId response parameter.</description></item>
        /// <item><description>After the AI template is added, you can call the <a href="https://help.aliyun.com/document_detail/102936.html">Query AI templates</a> operation to query the AI template ID, which is the value of the TemplateId response parameter.</description></item>
        /// </list>
        /// <remarks>
        /// <para>If you do not specify an AI template ID, the default AI template ID for automated review is used.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>a07a7f7d7d10eb9fd999e56ecc****</para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public string TemplateId { get; set; }

        /// <summary>
        /// <para>The custom settings. The value is a JSON string that supports settings such as message callbacks. For more information, refer to <a href="https://help.aliyun.com/document_detail/86952.html">UserData</a>.</para>
        /// <remarks>
        /// <para>To use message callbacks in this parameter, you must configure an HTTP callback URL and select the corresponding callback event types in the console. Otherwise, the callback settings do not take effect. For more information about how to configure HTTP callbacks in the console, refer to <a href="https://help.aliyun.com/document_detail/86071.html">Callback settings</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;MessageCallback&quot;:{&quot;CallbackURL&quot;:&quot;<a href="http://test.test.com%22%7D,%22Extend%22:%7B%22localId%22:%22xxx%22,%22test%22:%22www%22%7D%7D">http://test.test.com&quot;},&quot;Extend&quot;:{&quot;localId&quot;:&quot;xxx&quot;,&quot;test&quot;:&quot;www&quot;}}</a></para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

        /// <summary>
        /// <para>The name of the video review service when you use Alibaba Cloud Content Moderation Enhanced Edition for review. Default value: <c>videoDetection</c>. You can specify other supported service names.</para>
        /// 
        /// <b>Example:</b>
        /// <para>videoDetection</para>
        /// </summary>
        [NameInMap("VideoService")]
        [Validation(Required=false)]
        public string VideoService { get; set; }

        /// <summary>
        /// <para>The name of the audio review service when you use Alibaba Cloud Content Moderation Enhanced Edition for review. Default value: <c>audio_media_detection</c>. You can specify other supported service names.</para>
        /// 
        /// <b>Example:</b>
        /// <para>audio_media_detection</para>
        /// </summary>
        [NameInMap("VoiceService")]
        [Validation(Required=false)]
        public string VoiceService { get; set; }

    }

}
