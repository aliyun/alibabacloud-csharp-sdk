// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DAS20200116.Models
{
    public class GetQueryOptimizeDataTrendRequest : TeaModel {
        /// <summary>
        /// <para>The end time of the query. Specify the time in the UNIX timestamp format. Unit: milliseconds.</para>
        /// <remarks>
        /// <para>The end time must be later than the start time. The latest queryable data is up to 00:00:00 on the current day.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1643040000000</para>
        /// </summary>
        [NameInMap("End")]
        [Validation(Required=false)]
        public string End { get; set; }

        /// <summary>
        /// <para>The database engine. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>MySQL</b></description></item>
        /// <item><description><b>PolarDBMySQL</b></description></item>
        /// <item><description><b>PostgreSQL</b></description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MySQL</para>
        /// </summary>
        [NameInMap("Engine")]
        [Validation(Required=false)]
        public string Engine { get; set; }

        /// <summary>
        /// <para>The IDs of the instances. Separate multiple instance IDs with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>rm-2ze8g2am97624****</para>
        /// </summary>
        [NameInMap("InstanceIds")]
        [Validation(Required=false)]
        public string InstanceIds { get; set; }

        /// <summary>
        /// <para>The region where the instances reside. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>cn-china</b>: the Chinese mainland.</description></item>
        /// <item><description><b>cn-hongkong</b>: Hong Kong (China).</description></item>
        /// <item><description><b>ap-southeast-1</b>: Singapore.</description></item>
        /// </list>
        /// <para>This parameter takes effect only when the <b>InstanceIds</b> request parameter is left empty. If the <b>InstanceIds</b> request parameter is left empty, data is retrieved based on the region specified by the <b>Region</b> parameter, and the default region is <b>cn-china</b>. If the <b>InstanceIds</b> request parameter is not empty, data is retrieved based on the region of the first instance specified in <b>InstanceIds</b>, regardless of whether the <b>Region</b> parameter is specified.</para>
        /// <remarks>
        /// <para>For instances created in regions in the Chinese mainland, set this parameter to <b>cn-china</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cn-china</para>
        /// </summary>
        [NameInMap("Region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The start time of the query. Specify the time in the UNIX timestamp format. Unit: milliseconds.</para>
        /// <remarks>
        /// <para>The start time cannot be more than two months earlier than the current time.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1642435200000</para>
        /// </summary>
        [NameInMap("Start")]
        [Validation(Required=false)]
        public string Start { get; set; }

        /// <summary>
        /// <para>The reserved parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("TagNames")]
        [Validation(Required=false)]
        public string TagNames { get; set; }

    }

}
