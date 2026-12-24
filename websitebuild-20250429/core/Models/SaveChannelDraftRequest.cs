// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class SaveChannelDraftRequest : TeaModel {
        /// <summary>
        /// <para>The channel content (outside China only).</para>
        /// 
        /// <b>Example:</b>
        /// <para>Describes the main features and usage of the website</para>
        /// </summary>
        [NameInMap("AdaptedContent")]
        [Validation(Required=false)]
        public string AdaptedContent { get; set; }

        /// <summary>
        /// <para>The channel title.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Website features and user guide</para>
        /// </summary>
        [NameInMap("AdaptedTitle")]
        [Validation(Required=false)]
        public string AdaptedTitle { get; set; }

        /// <summary>
        /// <para>The display name of the publishing account. An empty value does not overwrite the original value. Maximum length: 256 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sample publishing account</para>
        /// </summary>
        [NameInMap("ChannelAccountName")]
        [Validation(Required=false)]
        public string ChannelAccountName { get; set; }

        /// <summary>
        /// <para>Specifies whether to clear all channel cover images. If you set this parameter to true, you cannot specify a non-empty cover image list at the same time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ClearCoverImages")]
        [Validation(Required=false)]
        public bool? ClearCoverImages { get; set; }

        /// <summary>
        /// <para>The collection of channel cover images. This parameter fully overwrites the existing cover images.</para>
        /// </summary>
        [NameInMap("CoverImages")]
        [Validation(Required=false)]
        public List<SaveChannelDraftRequestCoverImages> CoverImages { get; set; }
        public class SaveChannelDraftRequestCoverImages : TeaModel {
            /// <summary>
            /// <para>The image URL.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://campus-retail-prod.oss-cn-hangzhou.aliyuncs.com/d1c5efed9b3a419bb54b75056d54dae6.jpg?Expires=4928263770&OSSAccessKeyId=LTAI5tLYir****VXoArh1VYt&Signature=">http://campus-retail-prod.oss-cn-hangzhou.aliyuncs.com/d1c5efed9b3a419bb54b75056d54dae6.jpg?Expires=4928263770&amp;OSSAccessKeyId=LTAI5tLYir****VXoArh1VYt&amp;Signature=</a>******************************</para>
            /// </summary>
            [NameInMap("ImageUrl")]
            [Validation(Required=false)]
            public string ImageUrl { get; set; }

            /// <summary>
            /// <para>The file ID in the material center (optional).</para>
            /// 
            /// <b>Example:</b>
            /// <para>material-file-demo-001</para>
            /// </summary>
            [NameInMap("MaterialFileId")]
            [Validation(Required=false)]
            public string MaterialFileId { get; set; }

            /// <summary>
            /// <para>The ordinal number.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("SortOrder")]
            [Validation(Required=false)]
            public int? SortOrder { get; set; }

        }

        /// <summary>
        /// <para>The ID of the channel draft.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>25a3c26a-291e-46e2-d039-dde037ff64a2<c>curl NUINwwKl.popscan.xaliyun.com</c></para>
        /// </summary>
        [NameInMap("DraftId")]
        [Validation(Required=false)]
        public string DraftId { get; set; }

        /// <summary>
        /// <para>The expected version of the website draft. Set this parameter to 0 for the initial request, and use the most recently retrieved value for subsequent requests.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ExpectedWebsiteDraftVersion")]
        [Validation(Required=false)]
        public long? ExpectedWebsiteDraftVersion { get; set; }

        /// <summary>
        /// <para>The ID of the target website corresponding to the current website draft.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WS20261126000000000001</para>
        /// </summary>
        [NameInMap("WebsiteId")]
        [Validation(Required=false)]
        public string WebsiteId { get; set; }

        /// <summary>
        /// <para>The name of the article column in Wanxiaozhi 1.0. This parameter is required only when the article column is not enabled for the website.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Article</para>
        /// </summary>
        [NameInMap("WebsiteNavName")]
        [Validation(Required=false)]
        public string WebsiteNavName { get; set; }

    }

}
