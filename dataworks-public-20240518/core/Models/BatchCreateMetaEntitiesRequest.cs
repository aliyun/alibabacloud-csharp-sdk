// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class BatchCreateMetaEntitiesRequest : TeaModel {
        /// <summary>
        /// <para>The list of entities. You can specify up to 5 entities. All entities in the same batch must have the same entityType.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;EntityType&quot;:&quot;custom_entity-customer_api&quot;,&quot;Name&quot;:&quot;api_001&quot;}]</para>
        /// </summary>
        [NameInMap("Entities")]
        [Validation(Required=false)]
        public List<BatchCreateMetaEntitiesRequestEntities> Entities { get; set; }
        public class BatchCreateMetaEntitiesRequestEntities : TeaModel {
            /// <summary>
            /// <para>The attributes of the entity. Complex values must be serialized into JSON strings.</para>
            /// </summary>
            [NameInMap("Attributes")]
            [Validation(Required=false)]
            public Dictionary<string, string> Attributes { get; set; }

            /// <summary>
            /// <para>The comment.</para>
            /// 
            /// <b>Example:</b>
            /// <para>this is a comment</para>
            /// </summary>
            [NameInMap("Comment")]
            [Validation(Required=false)]
            public string Comment { get; set; }

            /// <summary>
            /// <para>The custom attribute values. The key is the custom attribute identifier, and the value currently supports only a single value.
            /// <notice>The custom attributes used here must be created in advance by calling the CreateCustomAttribute operation. For example, after you create a custom attribute with the ID <c>custom-attribute:owner_name</c> by calling the operation, you can configure {&quot;owner_name&quot;: [&quot;Bob&quot;]} here to set the custom attribute.</notice></para>
            /// </summary>
            [NameInMap("CustomAttributes")]
            [Validation(Required=false)]
            public Dictionary<string, List<string>> CustomAttributes { get; set; }

            /// <summary>
            /// <para>The entity type. All entities in the same batch must have the same entity type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Pure custom types, such as custom_entity-biz_api.</description></item>
            /// <item><description>Extended table types. If the metadata entity type custom_dw-table is registered, you can create objects of the corresponding database type custom_dw-database and table type custom_dw-table.</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>custom_entity-customer_api</para>
            /// </summary>
            [NameInMap("EntityType")]
            [Validation(Required=false)]
            public string EntityType { get; set; }

            /// <summary>
            /// <para>The name of the entity. The name can contain letters, digits, and underscores (_), and must start with a letter. The name can be up to 64 characters in length.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>api_001</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

        }

    }

}
