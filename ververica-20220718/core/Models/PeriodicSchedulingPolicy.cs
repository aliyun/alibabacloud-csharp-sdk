// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class PeriodicSchedulingPolicy : TeaModel {
        /// <summary>
        /// <para>Indicates whether the one-time trigger is completed.</para>
        /// </summary>
        [NameInMap("isFinished")]
        [Validation(Required=false)]
        public bool? IsFinished { get; set; }

        /// <summary>
        /// <para>The one-time trigger time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1723195800000</para>
        /// </summary>
        [NameInMap("onlyOnceTriggerTime")]
        [Validation(Required=false)]
        public long? OnlyOnceTriggerTime { get; set; }

        /// <summary>
        /// <para>Indicates whether the one-time trigger has expired.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("onlyOnceTriggerTimeIsExpired")]
        [Validation(Required=false)]
        public bool? OnlyOnceTriggerTimeIsExpired { get; set; }

        /// <summary>
        /// <para>The trigger cycle.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DAY</para>
        /// </summary>
        [NameInMap("periodicSchedulingLevel")]
        [Validation(Required=false)]
        public string PeriodicSchedulingLevel { get; set; }

        /// <summary>
        /// <para>The periodic trigger values.</para>
        /// </summary>
        [NameInMap("periodicSchedulingValues")]
        [Validation(Required=false)]
        public List<int?> PeriodicSchedulingValues { get; set; }

        /// <summary>
        /// <para>The periodic trigger time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1723199340000</para>
        /// </summary>
        [NameInMap("periodicTriggerTime")]
        [Validation(Required=false)]
        public long? PeriodicTriggerTime { get; set; }

        /// <summary>
        /// <para>The job resource settings.</para>
        /// </summary>
        [NameInMap("resourceSetting")]
        [Validation(Required=false)]
        public BriefResourceSetting ResourceSetting { get; set; }

    }

}
