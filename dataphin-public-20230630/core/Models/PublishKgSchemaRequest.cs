// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class PublishKgSchemaRequest : TeaModel {
        /// <summary>
        /// <para>The tenant ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpTenantId")]
        [Validation(Required=false)]
        public long? OpTenantId { get; set; }

        /// <summary>
        /// <para>The ID of the operator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

        /// <summary>
        /// <para>The publish command details.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("PublishCommand")]
        [Validation(Required=false)]
        public PublishKgSchemaRequestPublishCommand PublishCommand { get; set; }
        public class PublishKgSchemaRequestPublishCommand : TeaModel {
            /// <summary>
            /// <para>The data adjustment policies.</para>
            /// </summary>
            [NameInMap("DataAdjustmentPolicies")]
            [Validation(Required=false)]
            public List<PublishKgSchemaRequestPublishCommandDataAdjustmentPolicies> DataAdjustmentPolicies { get; set; }
            public class PublishKgSchemaRequestPublishCommandDataAdjustmentPolicies : TeaModel {
                /// <summary>
                /// <para>The backfill property default value policy. This parameter is valid only when PolicyType is set to BackFillDefault.</para>
                /// </summary>
                [NameInMap("BackFillDefaultValuePolicy")]
                [Validation(Required=false)]
                public PublishKgSchemaRequestPublishCommandDataAdjustmentPoliciesBackFillDefaultValuePolicy BackFillDefaultValuePolicy { get; set; }
                public class PublishKgSchemaRequestPublishCommandDataAdjustmentPoliciesBackFillDefaultValuePolicy : TeaModel {
                    /// <summary>
                    /// <para>The default value of the property to be backfilled.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>123</para>
                    /// </summary>
                    [NameInMap("DefaultValue")]
                    [Validation(Required=false)]
                    public string DefaultValue { get; set; }

                    /// <summary>
                    /// <para>The property code.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>name</para>
                    /// </summary>
                    [NameInMap("PropertyCode")]
                    [Validation(Required=false)]
                    public string PropertyCode { get; set; }

                }

                /// <summary>
                /// <para>The policy type. Valid values: BackFillDefault: backfills default values when a property changes from optional to required.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>BackFillDefault</para>
                /// </summary>
                [NameInMap("PolicyType")]
                [Validation(Required=false)]
                public string PolicyType { get; set; }

                /// <summary>
                /// <para>The policy effective type. Valid values: ENTITY: applies to entity types. RELATION: applies to relation types.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ENTITY</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The code of the entity type or relation type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Product</para>
                /// </summary>
                [NameInMap("TypeCode")]
                [Validation(Required=false)]
                public string TypeCode { get; set; }

            }

            /// <summary>
            /// <para>The description.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

        }

        /// <summary>
        /// <para>The model ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>f1d4559a4db044158305e2d89bccf81f</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
