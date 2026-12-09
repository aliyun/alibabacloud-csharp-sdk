// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20190315.Models
{
    public class DescribeElasticPlanResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of elastic plans.</para>
        /// </summary>
        [NameInMap("ElasticPlanList")]
        [Validation(Required=false)]
        public List<DescribeElasticPlanResponseBodyElasticPlanList> ElasticPlanList { get; set; }
        public class DescribeElasticPlanResponseBodyElasticPlanList : TeaModel {
            /// <summary>
            /// <para>The number of nodes in the elastic plan.</para>
            /// <list type="bullet">
            /// <item><description><para>If ElasticPlanType is set to <b>worker</b>, this parameter is not returned or 0 is returned.</para>
            /// </description></item>
            /// <item><description><para>If ElasticPlanType is set to <b>executorcombineworker</b> or <b>executor</b>, a value greater than 0 is returned.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("ElasticNodeNum")]
            [Validation(Required=false)]
            public int? ElasticNodeNum { get; set; }

            /// <summary>
            /// <para>The resource type of the elastic plan. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>worker</b>: Elastic I/O resources are scaled separately.</description></item>
            /// <item><description><b>executor</b>: Compute resources are scaled separately.</description></item>
            /// <item><description><b>executorcombineworker</b> (default): Compute and elastic I/O resources are scaled at the default ratio.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>worker</para>
            /// </summary>
            [NameInMap("ElasticPlanType")]
            [Validation(Required=false)]
            public string ElasticPlanType { get; set; }

            /// <summary>
            /// <para>The resource specifications supported for scale-out in the elastic plan. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>8 cores, 64 GB (default)</para>
            /// </description></item>
            /// <item><description><para>16 cores, 64 GB</para>
            /// </description></item>
            /// <item><description><para>32 cores, 64 GB</para>
            /// </description></item>
            /// <item><description><para>64 cores, 128 GB</para>
            /// </description></item>
            /// <item><description><para>12 cores, 96 GB</para>
            /// </description></item>
            /// <item><description><para>24 cores, 96 GB</para>
            /// </description></item>
            /// <item><description><para>52 cores, 86 GB</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>16 Core 64 GB</para>
            /// </summary>
            [NameInMap("ElasticPlanWorkerSpec")]
            [Validation(Required=false)]
            public string ElasticPlanWorkerSpec { get; set; }

            /// <summary>
            /// <para>Specifies whether the elastic plan is enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b> (default): The elastic plan is enabled.</description></item>
            /// <item><description><b>false</b>: The elastic plan is disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Enable")]
            [Validation(Required=false)]
            public bool? Enable { get; set; }

            /// <summary>
            /// <para>The end date of the elastic plan. This parameter is returned only when the end date of the elastic plan is specified. Format: yyyy-MM-dd.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-12-09</para>
            /// </summary>
            [NameInMap("EndDay")]
            [Validation(Required=false)]
            public string EndDay { get; set; }

            /// <summary>
            /// <para>The restoration time of the elastic plan. The interval between the restoration time and the scale-out time of the elastic plan cannot exceed 24 hours. Format: HH:mm:ss.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10:00:00</para>
            /// </summary>
            [NameInMap("EndTime")]
            [Validation(Required=false)]
            public string EndTime { get; set; }

            /// <summary>
            /// <para>The monthly execution cycle of the elastic plan. The value indicates the day of the month. Separate multiple days with commas (,).</para>
            /// 
            /// <b>Example:</b>
            /// <para>1,15,25</para>
            /// </summary>
            [NameInMap("MonthlyRepeat")]
            [Validation(Required=false)]
            public string MonthlyRepeat { get; set; }

            /// <summary>
            /// <para>The name of the elastic plan.</para>
            /// 
            /// <b>Example:</b>
            /// <para>realtime</para>
            /// </summary>
            [NameInMap("PlanName")]
            [Validation(Required=false)]
            public string PlanName { get; set; }

            /// <summary>
            /// <para>The name of the resource group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>USER_DEFAULT</para>
            /// </summary>
            [NameInMap("ResourcePoolName")]
            [Validation(Required=false)]
            public string ResourcePoolName { get; set; }

            /// <summary>
            /// <para>The start date of the elastic plan. This parameter is returned only when the start date of the elastic plan is specified. Format: yyyy-MM-dd.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-12-02</para>
            /// </summary>
            [NameInMap("StartDay")]
            [Validation(Required=false)]
            public string StartDay { get; set; }

            /// <summary>
            /// <para>The scale-out time of the elastic plan. Format: HH:mm:ss.</para>
            /// 
            /// <b>Example:</b>
            /// <para>08:00:00</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public string StartTime { get; set; }

            /// <summary>
            /// <para>The weekly execution cycle of the elastic plan. Valid values: 0 to 6, which indicate Sunday to Saturday. Separate multiple days with commas (,).</para>
            /// 
            /// <b>Example:</b>
            /// <para>3,4,5,6</para>
            /// </summary>
            [NameInMap("WeeklyRepeat")]
            [Validation(Required=false)]
            public string WeeklyRepeat { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1AD222E9-E606-4A42-BF6D-8A4442913CEF</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
