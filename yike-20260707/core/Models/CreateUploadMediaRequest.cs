// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class CreateUploadMediaRequest : TeaModel {
        /// <summary>
        /// <para>The <b>business configuration JSON</b>, which includes ProductionId and FolderId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;ProductionId&quot;: &quot;pd_***&quot;, &quot;FolderId&quot;: &quot;fd_***&quot;}</para>
        /// </summary>
        [NameInMap("BizConfig")]
        [Validation(Required=false)]
        public string BizConfig { get; set; }

        /// <summary>
        /// <para>The upload credential type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>STS_TOKEN: Default value. Used for direct upload by using the OSS SDK.</description></item>
        /// <item><description>POST_POLICY: Used for form-based upload.</description></item>
        /// <item><description>PRESIGNED_URL: Used for pre-signed PUT upload.</description></item>
        /// <item><description>UPLOAD_TICKET: Ticket mode. The actual credential is issued only when the ticket is exchanged.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>STS_TOKEN</para>
        /// </summary>
        [NameInMap("CredentialType")]
        [Validation(Required=false)]
        public string CredentialType { get; set; }

        /// <summary>
        /// <para>The entity ID. Default value: AiSaasMediaAsset. You can ignore this parameter for general calls.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AiSaasMediaAsset</para>
        /// </summary>
        [NameInMap("EntityId")]
        [Validation(Required=false)]
        public string EntityId { get; set; }

        /// <summary>
        /// <para>The file information, formatted as a JSON string. This parameter is required when creating a new media asset. The Type field is required and valid values are video, audio, and image. Optional fields include Name (file name), Ext (file name extension without the dot), and Size (file size in bytes). This parameter can be omitted when overwriting an existing media asset (Overwrite=true). If omitted, the original media asset type and source file name extension are used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Type&quot;:&quot;video&quot;,&quot;Name&quot;:&quot;demo.mp4&quot;,&quot;Ext&quot;:&quot;mp4&quot;,&quot;Size&quot;:10485760}</para>
        /// </summary>
        [NameInMap("FileInfo")]
        [Validation(Required=false)]
        public string FileInfo { get; set; }

        /// <summary>
        /// <para>The ID of the existing media asset. This parameter is required when Overwrite is set to true for overwriting an existing media asset. When CredentialType is set to UPLOAD_TICKET, this parameter indicates a ticket exchange. Do not specify this parameter in other credential modes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b7e94fc0e*****6e7c5486601</para>
        /// </summary>
        [NameInMap("MediaId")]
        [Validation(Required=false)]
        public string MediaId { get; set; }

        /// <summary>
        /// <para>The media metadata, formatted as a JSON string. This parameter is required when creating a new media asset. It can include the following fields: Title (title, defaults to FileInfo.Name if not specified), Description, CateId (category ID), Tags (comma-separated), BusinessType (falls back to general for invalid values), CoverURL, DynamicMetaData (JSON string, such as ProductionId), ReferenceId (external reference ID), and RegisterConfig (object containing SearchLibName to specify the search library). This parameter can be omitted when overwriting an existing media asset.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Title&quot;:&quot;demo&quot;,&quot;Description&quot;:&quot;test&quot;,&quot;Tags&quot;:&quot;test,demo&quot;,&quot;BusinessType&quot;:&quot;general&quot;,&quot;DynamicMetaData&quot;:&quot;{&quot;ProductionId&quot;:&quot;pd_123456&quot;}&quot;}</para>
        /// </summary>
        [NameInMap("MediaMetaData")]
        [Validation(Required=false)]
        public string MediaMetaData { get; set; }

        /// <summary>
        /// <para>Specifies whether to overwrite the existing media asset. Default value: false. If this parameter is set to true, MediaId is required. The original media asset is reset by clearing old files, snapshots, and analysis artifacts, and its status is set to uploading. Then, credentials are reissued as if it were the first upload.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Overwrite")]
        [Validation(Required=false)]
        public bool? Overwrite { get; set; }

        /// <summary>
        /// <para>The project ID. This parameter has the highest priority and is written to dynamicMetaData.ProductionId, overwriting the value with the same name in DynamicMetaData. It is automatically paired with the default folder fd__default. Only the default entity is supported. If a non-default entity is specified, an InvalidParameter error is returned. If this parameter is not specified, the system falls back to retrieving ProductionId from the existing data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pd_123456</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public string ProjectId { get; set; }

        /// <summary>
        /// <para>The specified storage location in the bucket.endpoint format. If this parameter is not specified, the default bucket selection policy is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>yike-shared-ap-southeast-1-1.oss-ap-southeast-1.aliyuncs.com</para>
        /// </summary>
        [NameInMap("StorageLocation")]
        [Validation(Required=false)]
        public string StorageLocation { get; set; }

        /// <summary>
        /// <para>The custom user data, formatted as a JSON string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;bizId&quot;:&quot;order-123&quot;}</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
