// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class Chart : TeaModel {
        /// <summary>
        /// <para>action</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;type&quot;: &quot;drilldown&quot;,
        ///   &quot;openLogstore&quot;: {
        ///     &quot;logstore&quot;: &quot;nginx-access-log&quot;,
        ///     &quot;query&quot;: &quot;status: 500&quot;
        ///   }
        /// }</para>
        /// </summary>
        [NameInMap("action")]
        [Validation(Required=false)]
        public Dictionary<string, object> Action { get; set; }

        /// <summary>
        /// <para>The chart display configuration.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;xAxis&quot;: [&quot;time&quot;],
        ///   &quot;yAxis&quot;: [&quot;count&quot;],
        ///   &quot;xPos&quot;: 0,
        ///   &quot;yPos&quot;: 0,
        ///   &quot;width&quot;: 10,
        ///   &quot;height&quot;: 8,
        ///   &quot;showTitle&quot;: true,
        ///   &quot;showLegend&quot;: true,
        ///   &quot;legendPosition&quot;: &quot;bottom&quot;,
        ///   &quot;lineWidth&quot;: 2,
        ///   &quot;showPoint&quot;: true,
        ///   &quot;fillArea&quot;: false
        /// }</para>
        /// </summary>
        [NameInMap("display")]
        [Validation(Required=false)]
        public Dictionary<string, object> Display { get; set; }

        /// <summary>
        /// <para>The query configuration.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;logstore&quot;: &quot;nginx-access-log&quot;,
        ///   &quot;query&quot;: &quot;(*)| SELECT date_format(<b>time</b> - <b>time</b> % 60, &quot;%H:%i:%s&quot;) as time, count(1) as count GROUP BY time ORDER BY time&quot;,
        ///   &quot;timeSpanType&quot;: &quot;Relative&quot;,
        ///   &quot;start&quot;: &quot;-1h&quot;,
        ///   &quot;end&quot;: &quot;now&quot;
        /// }</para>
        /// </summary>
        [NameInMap("search")]
        [Validation(Required=false)]
        public Dictionary<string, object> Search { get; set; }

        /// <summary>
        /// <para>The chart title.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my-chart</para>
        /// </summary>
        [NameInMap("title")]
        [Validation(Required=false)]
        public string Title { get; set; }

        /// <summary>
        /// <para>The chart type.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>linepro</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
