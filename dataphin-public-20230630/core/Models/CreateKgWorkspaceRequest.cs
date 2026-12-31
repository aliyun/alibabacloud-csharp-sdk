// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class CreateKgWorkspaceRequest : TeaModel {
        /// <summary>
        /// <para>The request to create a knowledge graph workspace.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("CreateCommand")]
        [Validation(Required=false)]
        public CreateKgWorkspaceRequestCreateCommand CreateCommand { get; set; }
        public class CreateKgWorkspaceRequestCreateCommand : TeaModel {
            /// <summary>
            /// <para>The database name of the referenced graph engine data source.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>neo4j</para>
            /// </summary>
            [NameInMap("DbName")]
            [Validation(Required=false)]
            public string DbName { get; set; }

            /// <summary>
            /// <para>The description of the knowledge graph workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Enterprise business relationship knowledge graph workspace</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The ID of the referenced graph engine data source.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7011001</para>
            /// </summary>
            [NameInMap("DsId")]
            [Validation(Required=false)]
            public string DsId { get; set; }

            /// <summary>
            /// <para>The type of the referenced graph engine data source. Valid values: NEO4J and LINDORM.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>NEO4J</para>
            /// </summary>
            [NameInMap("DsType")]
            [Validation(Required=false)]
            public string DsType { get; set; }

            /// <summary>
            /// <para>The name of the knowledge graph workspace.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Enterprise knowledge graph</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The referenced embedding model. If this parameter is not specified, no embedding model is configured for the workspace.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("RefEmbeddingLlm")]
            [Validation(Required=false)]
            public CreateKgWorkspaceRequestCreateCommandRefEmbeddingLlm RefEmbeddingLlm { get; set; }
            public class CreateKgWorkspaceRequestCreateCommandRefEmbeddingLlm : TeaModel {
                /// <summary>
                /// <para>The vector dimensions of the embedding model.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1024</para>
                /// </summary>
                [NameInMap("Dimensions")]
                [Validation(Required=false)]
                public int? Dimensions { get; set; }

                /// <summary>
                /// <para>The ID of the model.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2001</para>
                /// </summary>
                [NameInMap("ModelId")]
                [Validation(Required=false)]
                public long? ModelId { get; set; }

                /// <summary>
                /// <para>The ID of the provider.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1001</para>
                /// </summary>
                [NameInMap("ProviderId")]
                [Validation(Required=false)]
                public long? ProviderId { get; set; }

            }

        }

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
        /// <para>The operator user ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

    }

}
