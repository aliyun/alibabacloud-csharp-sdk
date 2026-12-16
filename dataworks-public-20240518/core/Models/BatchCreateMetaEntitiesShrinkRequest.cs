// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class BatchCreateMetaEntitiesShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The list of entities. You can specify up to 5 entities. All entities in the same batch must have the same entityType.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;EntityType&quot;:&quot;custom_entity-customer_api&quot;,&quot;Name&quot;:&quot;api_001&quot;}]</para>
        /// </summary>
        [NameInMap("Entities")]
        [Validation(Required=false)]
        public string EntitiesShrink { get; set; }

    }

}
