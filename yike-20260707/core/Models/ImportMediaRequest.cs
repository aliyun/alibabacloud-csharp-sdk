// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class ImportMediaRequest : TeaModel {
        /// <summary>
        /// <para>The archive location of the media asset, in JSON format. You can specify ProductionId (project ID) and FolderId (folder ID). If you do not specify this parameter, the media asset is archived in the default project and default folder.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;ProductionId&quot;:&quot;pd_158518******8001&quot;}</para>
        /// </summary>
        [NameInMap("BizConfig")]
        [Validation(Required=false)]
        public string BizConfig { get; set; }

        /// <summary>
        /// <para>The category ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CategoryId")]
        [Validation(Required=false)]
        public long? CategoryId { get; set; }

        /// <summary>
        /// <para>The URL of the cover image. This parameter is valid only for video media assets.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://outin-55c9ab3fb1b911ee817b00163e32b0a3.oss-cn-shanghai.aliyuncs.com/60425a2758a971f181385017f0e90102/covers/ice-generated/d4aee2d6c6f84769ac89f18c667699c6-cover.png">https://outin-55c9ab3fb1b911ee817b00163e32b0a3.oss-cn-shanghai.aliyuncs.com/60425a2758a971f181385017f0e90102/covers/ice-generated/d4aee2d6c6f84769ac89f18c667699c6-cover.png</a></para>
        /// </summary>
        [NameInMap("CoverURL")]
        [Validation(Required=false)]
        public string CoverURL { get; set; }

        /// <summary>
        /// <para>The description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The dynamic metadata.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("DynamicMetaData")]
        [Validation(Required=false)]
        public string DynamicMetaData { get; set; }

        /// <summary>
        /// <para>The entity ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>urn:cruise:mock-saml-idp</para>
        /// </summary>
        [NameInMap("EntityId")]
        [Validation(Required=false)]
        public string EntityId { get; set; }

        /// <summary>
        /// <para>The source of the media asset. Set the value to url.</para>
        /// 
        /// <b>Example:</b>
        /// <para>url</para>
        /// </summary>
        [NameInMap("ImportSource")]
        [Validation(Required=false)]
        public string ImportSource { get; set; }

        /// <summary>
        /// <para>The URL of the media asset.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example-bucket.oss-cn-shanghai.aliyuncs.com/example.mp4">https://example-bucket.oss-cn-shanghai.aliyuncs.com/example.mp4</a></para>
        /// </summary>
        [NameInMap("InputURL")]
        [Validation(Required=false)]
        public string InputURL { get; set; }

        /// <summary>
        /// <para>The tags. Separate multiple tags with commas.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Advanced image-to-video, AI-generated</para>
        /// </summary>
        [NameInMap("MediaTags")]
        [Validation(Required=false)]
        public string MediaTags { get; set; }

        /// <summary>
        /// <para>The type of the media asset.</para>
        /// 
        /// <b>Example:</b>
        /// <para>video</para>
        /// </summary>
        [NameInMap("MediaType")]
        [Validation(Required=false)]
        public string MediaType { get; set; }

        /// <summary>
        /// <para>Specifies whether to overwrite existing media assets.</para>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("Overwrite")]
        [Validation(Required=false)]
        public bool? Overwrite { get; set; }

        /// <summary>
        /// <para>The project ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pd_123456</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public string ProjectId { get; set; }

        /// <summary>
        /// <para>The user-defined unique identifier.</para>
        /// 
        /// <b>Example:</b>
        /// <para>md435****36754</para>
        /// </summary>
        [NameInMap("ReferenceId")]
        [Validation(Required=false)]
        public string ReferenceId { get; set; }

        /// <summary>
        /// <para>The configuration for registering the media asset.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;SearchLibName&quot;:&quot;AiSaasLib_34140718_MA&quot;}</para>
        /// </summary>
        [NameInMap("RegisterConfig")]
        [Validation(Required=false)]
        public string RegisterConfig { get; set; }

        /// <summary>
        /// <para>The title.</para>
        /// 
        /// <b>Example:</b>
        /// <para>title</para>
        /// </summary>
        [NameInMap("Title")]
        [Validation(Required=false)]
        public string Title { get; set; }

        /// <summary>
        /// <para>The user data. The maximum size is 1,024 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

        /// <summary>
        /// <para>The properties of the media asset, in JSON format. Required properties that are not specified are populated with default values.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;MainUserId&quot;:&quot;158518******8001&quot;,&quot;MediaAssetType&quot;:&quot;HistoricalUpload&quot;}</para>
        /// </summary>
        [NameInMap("YikeAssetConfig")]
        [Validation(Required=false)]
        public string YikeAssetConfig { get; set; }

    }

}
