// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class IncidentEscalationStageForView : TeaModel {
        /// <summary>
        /// <para>The number of loop notifications.</para>
        /// </summary>
        [NameInMap("cycleNotifyCount")]
        [Validation(Required=false)]
        public int? CycleNotifyCount { get; set; }

        /// <summary>
        /// <para>The loop notification interval.</para>
        /// </summary>
        [NameInMap("cycleNotifyInterval")]
        [Validation(Required=false)]
        public int? CycleNotifyInterval { get; set; }

        /// <summary>
        /// <para>The effective time range.</para>
        /// </summary>
        [NameInMap("effectTimeRange")]
        [Validation(Required=false)]
        public EffectTimeRange EffectTimeRange { get; set; }

        /// <summary>
        /// <para>The stage index.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("index")]
        [Validation(Required=false)]
        public int? Index { get; set; }

        /// <summary>
        /// <para>The list of notification channels.</para>
        /// </summary>
        [NameInMap("notifyChannels")]
        [Validation(Required=false)]
        public List<NotifyChannel> NotifyChannels { get; set; }

        /// <summary>
        /// <para>The target event state.</para>
        /// </summary>
        [NameInMap("targetIncidentState")]
        [Validation(Required=false)]
        public string TargetIncidentState { get; set; }

        /// <summary>
        /// <para>The trigger delay time.</para>
        /// </summary>
        [NameInMap("triggerDelay")]
        [Validation(Required=false)]
        public int? TriggerDelay { get; set; }

    }

}
