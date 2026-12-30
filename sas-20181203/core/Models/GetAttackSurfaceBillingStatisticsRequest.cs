// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetAttackSurfaceBillingStatisticsRequest : TeaModel {
        /// <summary>
        /// <para>The end date for the trend query. The value is a millisecond timestamp that corresponds to 00:00:00 on the specified day. The interval is closed. The default value varies by scenario: yesterday for PostPaidTrendLicense, and today for PostPaidTrendCredits.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1798473600000</para>
        /// </summary>
        [NameInMap("EndDate")]
        [Validation(Required=false)]
        public long? EndDate { get; set; }

        /// <summary>
        /// <para>The list of query scenarios. You can specify multiple scenarios at a time. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>AssetTotal</b>: The total number of assets and billable assets.</description></item>
        /// <item><description><b>PostPaidTrendLicense</b>: The daily trend of excess usage calculated by asset count.</description></item>
        /// <item><description><b>PostPaidTrendCredits</b>: The daily trend of excess usage calculated by credit quota.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Scene")]
        [Validation(Required=false)]
        public List<string> Scene { get; set; }

        /// <summary>
        /// <para>The start date for the trend query. The value is a millisecond timestamp that corresponds to 00:00:00 on the specified day. The interval is closed. Default value: 30 days before today. The maximum time span between StartDate and EndDate is 30 days. If the time span exceeds 30 days, the start date is automatically truncated to 30 days before the end date.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1796054400000</para>
        /// </summary>
        [NameInMap("StartDate")]
        [Validation(Required=false)]
        public long? StartDate { get; set; }

    }

}
