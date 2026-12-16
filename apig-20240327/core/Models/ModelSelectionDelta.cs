// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class ModelSelectionDelta : TeaModel {
        /// <summary>
        /// <para>The actual source model IDs to add to the unique ModelAPI. Already selected IDs are not added again.</para>
        /// </summary>
        [NameInMap("addModelCardIds")]
        [Validation(Required=false)]
        public List<string> AddModelCardIds { get; set; }

        /// <summary>
        /// <para>The model group IDs to add to the enabled scope. The models are enabled based on the current members of the group.</para>
        /// </summary>
        [NameInMap("addModelGroupIds")]
        [Validation(Required=false)]
        public List<string> AddModelGroupIds { get; set; }

        /// <summary>
        /// <para>The model IDs for which to disable direct invocation entry points. Other models can still use them as fallbacks or logical model targets.</para>
        /// </summary>
        [NameInMap("closeModelCardIds")]
        [Validation(Required=false)]
        public List<string> CloseModelCardIds { get; set; }

        /// <summary>
        /// <para>The actual source model IDs to remove from the unique ModelAPI. This does not delete the models from the source, and you cannot clear the API or remove fallback models that are still referenced by other entry points.</para>
        /// </summary>
        [NameInMap("removeModelCardIds")]
        [Validation(Required=false)]
        public List<string> RemoveModelCardIds { get; set; }

        /// <summary>
        /// <para>The model group IDs to remove from the enabled scope. Models that are still included in other selections remain enabled.</para>
        /// </summary>
        [NameInMap("removeModelGroupIds")]
        [Validation(Required=false)]
        public List<string> RemoveModelGroupIds { get; set; }

    }

}
