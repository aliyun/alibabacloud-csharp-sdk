// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Vod20170321.Models
{
    public class SubmitAIImageAuditJobRequest : TeaModel {
        /// <summary>
        /// <para>The image review engine. If this parameter is not specified, MTS review is used. If you set this parameter to <c>GreenEnhanced</c>, Content Moderation Enhanced Edition is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>GreenEnhanced</para>
        /// </summary>
        [NameInMap("CensorProvider")]
        [Validation(Required=false)]
        public string CensorProvider { get; set; }

        /// <summary>
        /// <para>The image review service name when you use Content Moderation Enhanced Edition for review. If this parameter is not specified, <c>baselineCheck</c> (general baseline check) is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>baselineCheck</para>
        /// </summary>
        [NameInMap("ImageService")]
        [Validation(Required=false)]
        public string ImageService { get; set; }

        /// <summary>
        /// <para>The configuration information of the review task.</para>
        /// <list type="bullet">
        /// <item><description>Other configuration items for the review task. Currently, only the ResourceType field is supported. This field specifies the media file type, and the review standards and rules can be adjusted based on the type.</description></item>
        /// <item><description>ResourceType usage instructions: Only letters, digits, and underscores are allowed.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>You can customize the ResourceType field based on the usage instructions. After customization, <a href="https://yida.alibaba-inc.com/o/ticketapply">fill out the Yida form</a> and commit it to Alibaba Cloud for spooling before the changes take effect.</description></item>
        /// <item><description>To adjust the review standards and rules for a specific ResourceType, <a href="https://yida.alibaba-inc.com/o/ticketapply">fill out the Yida form</a> to request technical support.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;ResourceType&quot;:&quot;****_short_video&quot;}</para>
        /// </summary>
        [NameInMap("MediaAuditConfiguration")]
        [Validation(Required=false)]
        public string MediaAuditConfiguration { get; set; }

        /// <summary>
        /// <para>The image ID.</para>
        /// <para>The unique identifier of the image returned after the image is uploaded to ApsaraVideo VOD.</para>
        /// <para>Before uploading the image, call the <a href="~~CreateUploadImage~~">CreateUploadImage</a> operation to obtain the upload URL and credential, and then upload the file. The CreateUploadImage operation only retrieves the upload URL and credential and does not upload the file.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>f1aa3024aee64*****6dc8ca20dbc320</para>
        /// </summary>
        [NameInMap("MediaId")]
        [Validation(Required=false)]
        public string MediaId { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public string OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public string ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The image review parameters passed to Content Moderation Enhanced Edition, in JSON string format. You can use <c>dataId</c> to identify the image to be reviewed. ApsaraVideo VOD automatically populates <c>imageUrl</c> and overwrites any passed value with the same name. If JSON parsing fails, the system ignores the custom parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;dataId&quot;:&quot;image-audit-001&quot;}</para>
        /// </summary>
        [NameInMap("ServiceParameters")]
        [Validation(Required=false)]
        public string ServiceParameters { get; set; }

        /// <summary>
        /// <para>The AI template ID. You can obtain the ID by using one of the following methods:</para>
        /// <list type="bullet">
        /// <item><description>Call the <a href="https://help.aliyun.com/document_detail/102930.html">Add an AI template</a> operation. The AI template ID is the value of the TemplateId response parameter.</description></item>
        /// <item><description>After the AI template is added, call the <a href="https://help.aliyun.com/document_detail/102936.html">Query AI templates</a> operation to query the AI template ID. The ID is the value of the TemplateId response parameter.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a07a7f7d7d10eb9fd999e56ecc****</para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public string TemplateId { get; set; }

    }

}
