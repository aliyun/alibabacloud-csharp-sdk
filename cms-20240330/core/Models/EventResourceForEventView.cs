// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class EventResourceForEventView : TeaModel {
        /// <summary>
        /// <para>The resource entity.</para>
        /// </summary>
        [NameInMap("entity")]
        [Validation(Required=false)]
        public EventResourceForEventViewEntity Entity { get; set; }
        public class EventResourceForEventViewEntity : TeaModel {
            /// <summary>
            /// <para>The product domain to which the resource belongs.</para>
            /// </summary>
            [NameInMap("domain")]
            [Validation(Required=false)]
            public string Domain { get; set; }

            /// <summary>
            /// <para>The instance ID.</para>
            /// </summary>
            [NameInMap("entityId")]
            [Validation(Required=false)]
            public string EntityId { get; set; }

            /// <summary>
            /// <para>The specific type of the resource.</para>
            /// </summary>
            [NameInMap("entityType")]
            [Validation(Required=false)]
            public string EntityType { get; set; }

            /// <summary>
            /// <para>Extra properties of the resource.</para>
            /// </summary>
            [NameInMap("prop")]
            [Validation(Required=false)]
            public Dictionary<string, object> Prop { get; set; }

        }

        /// <summary>
        /// <para>The tags.</para>
        /// </summary>
        [NameInMap("tags")]
        [Validation(Required=false)]
        public Dictionary<string, object> Tags { get; set; }

    }

}
