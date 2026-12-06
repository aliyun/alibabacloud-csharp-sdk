// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class PublishAppInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The artifact digest confirmed by the customer.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa</para>
        /// </summary>
        [NameInMap("ArtifactDigest")]
        [Validation(Required=false)]
        public string ArtifactDigest { get; set; }

        /// <summary>
        /// <para>The business ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WD20250821161210000001</para>
        /// </summary>
        [NameInMap("BizId")]
        [Validation(Required=false)]
        public string BizId { get; set; }

        /// <summary>
        /// <para>The candidate ID confirmed by the customer.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cand-123e4567-e89b-42d3-a456-426614174000</para>
        /// </summary>
        [NameInMap("CandidateId")]
        [Validation(Required=false)]
        public string CandidateId { get; set; }

        /// <summary>
        /// <para>The deployment channel.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PC</para>
        /// </summary>
        [NameInMap("DeployChannel")]
        [Validation(Required=false)]
        public string DeployChannel { get; set; }

        /// <summary>
        /// <para>The publish description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CREATE_BY_NLB.nlb-jcvs5sm9l8um84zbfa</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The extension parameters for audit material revision.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("Ext")]
        [Validation(Required=false)]
        public string Ext { get; set; }

        /// <summary>
        /// <para>The idempotency key for confirmation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-42d3-a456-426614174000</para>
        /// </summary>
        [NameInMap("IdempotencyKey")]
        [Validation(Required=false)]
        public string IdempotencyKey { get; set; }

        /// <summary>
        /// <para>The logical version number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>111</para>
        /// </summary>
        [NameInMap("LogicalNumber")]
        [Validation(Required=false)]
        public int? LogicalNumber { get; set; }

        /// <summary>
        /// <para>The AppID of the target mini program.</para>
        /// 
        /// <b>Example:</b>
        /// <para>wx0000000000000000</para>
        /// </summary>
        [NameInMap("PlatformAppid")]
        [Validation(Required=false)]
        public string PlatformAppid { get; set; }

        /// <summary>
        /// <para>The plugin declaration hash confirmed by the customer.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sha256:cccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccc</para>
        /// </summary>
        [NameInMap("PluginDeclarationHash")]
        [Validation(Required=false)]
        public string PluginDeclarationHash { get; set; }

        /// <summary>
        /// <para>The privacy draft ID confirmed by the customer.</para>
        /// 
        /// <b>Example:</b>
        /// <para>draft-123e4567-e89b-42d3-a456-426614174000</para>
        /// </summary>
        [NameInMap("PrivacyDraftId")]
        [Validation(Required=false)]
        public string PrivacyDraftId { get; set; }

        /// <summary>
        /// <para>The privacy statement revision confirmed by the customer.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sha256:bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb</para>
        /// </summary>
        [NameInMap("PrivacyRevision")]
        [Validation(Required=false)]
        public string PrivacyRevision { get; set; }

        /// <summary>
        /// <para>The publish number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("PublishNumber")]
        [Validation(Required=false)]
        public string PublishNumber { get; set; }

        /// <summary>
        /// <para>The ID of the target publish order to confirm or cancel. It must be consistent when provided together with an action suffix.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000001</para>
        /// </summary>
        [NameInMap("PublishOrderId")]
        [Validation(Required=false)]
        public long? PublishOrderId { get; set; }

        /// <summary>
        /// <para>The upload sequence confirmed by the customer.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("UploadSequence")]
        [Validation(Required=false)]
        public long? UploadSequence { get; set; }

        /// <summary>
        /// <para>The action.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BUILD</para>
        /// </summary>
        [NameInMap("WeappAction")]
        [Validation(Required=false)]
        public string WeappAction { get; set; }

    }

}
