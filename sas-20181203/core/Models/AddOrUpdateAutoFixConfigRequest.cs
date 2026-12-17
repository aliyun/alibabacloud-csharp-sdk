// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class AddOrUpdateAutoFixConfigRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether the configuration applies to all assets. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: No. The configuration applies only to the assets specified by Uuids.</description></item>
        /// <item><description><b>1</b>: Yes.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("AllUuid")]
        [Validation(Required=false)]
        public int? AllUuid { get; set; }

        /// <summary>
        /// <para>The idempotency parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>02fb3da4-130e-11e9-8e44-0016e04115b</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The ID of the automatic fix configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345</para>
        /// </summary>
        [NameInMap("ConfigId")]
        [Validation(Required=false)]
        public string ConfigId { get; set; }

        /// <summary>
        /// <para>Specifies whether the automatic fix configuration is enabled. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Disabled.</description></item>
        /// <item><description><b>1</b>: Enabled.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Enable")]
        [Validation(Required=false)]
        public int? Enable { get; set; }

        /// <summary>
        /// <para>The priority levels of the vulnerabilities to be fixed. Separate multiple levels with commas (,). Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>asap</b>: High priority.</description></item>
        /// <item><description><b>later</b>: Medium priority.</description></item>
        /// <item><description><b>nntf</b>: Low priority.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>asap,later,nntf</para>
        /// </summary>
        [NameInMap("Necessity")]
        [Validation(Required=false)]
        public string Necessity { get; set; }

        /// <summary>
        /// <para>Specifies whether to create a snapshot before the fix. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Do not create a snapshot.</description></item>
        /// <item><description><b>1</b>: Create a snapshot.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("NeedSnapshot")]
        [Validation(Required=false)]
        public int? NeedSnapshot { get; set; }

        /// <summary>
        /// <para>The unit of the fix cycle. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>day</b>: Day.</description></item>
        /// <item><description><b>week</b>: Week. Default value: day.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>day</para>
        /// </summary>
        [NameInMap("PeriodUnit")]
        [Validation(Required=false)]
        public string PeriodUnit { get; set; }

        /// <summary>
        /// <para>The list of vulnerability rules for automatic fixes. The value is a JSON string. Array elements include type (vulnerability type) and name (vulnerability name).</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;type&quot;:&quot;cve&quot;,&quot;name&quot;:&quot;anolisos:8.4:ANSA-2022:0001&quot;}]</para>
        /// </summary>
        [NameInMap("Rules")]
        [Validation(Required=false)]
        public string Rules { get; set; }

        /// <summary>
        /// <para>The name of the snapshot to be created when the fix operation is executed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sas_fix_2024-12-04</para>
        /// </summary>
        [NameInMap("SnapshotName")]
        [Validation(Required=false)]
        public string SnapshotName { get; set; }

        /// <summary>
        /// <para>The retention period of the snapshot created before the fix. Unit: days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7</para>
        /// </summary>
        [NameInMap("SnapshotTime")]
        [Validation(Required=false)]
        public int? SnapshotTime { get; set; }

        /// <summary>
        /// <para>The start time of the automatic fix task. The value is a UNIX timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1657244824669</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>The end hour of the daily execution window for the fix task. Valid values: 0 to 24. Default value: 24. Unit: hours.</para>
        /// 
        /// <b>Example:</b>
        /// <para>24</para>
        /// </summary>
        [NameInMap("TargetEndTime")]
        [Validation(Required=false)]
        public int? TargetEndTime { get; set; }

        /// <summary>
        /// <para>The start hour of the daily execution window for the fix task. Valid values: 0 to 24. Default value: 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("TargetStartTime")]
        [Validation(Required=false)]
        public int? TargetStartTime { get; set; }

        /// <summary>
        /// <para>The type of the automatic fix task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>cron</b>: Periodic task.</description></item>
        /// <item><description><b>once</b>: One-time task.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cron</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
