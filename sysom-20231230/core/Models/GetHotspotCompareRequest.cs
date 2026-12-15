// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SysOM20231230.Models
{
    public class GetHotspotCompareRequest : TeaModel {
        /// <summary>
        /// <para>The first end time.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1725415774000</para>
        /// </summary>
        [NameInMap("beg1_end")]
        [Validation(Required=false)]
        public long? Beg1End { get; set; }

        /// <summary>
        /// <para>The first start time.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1725415474000</para>
        /// </summary>
        [NameInMap("beg1_start")]
        [Validation(Required=false)]
        public long? Beg1Start { get; set; }

        /// <summary>
        /// <para>The second end time.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1725415774000</para>
        /// </summary>
        [NameInMap("beg2_end")]
        [Validation(Required=false)]
        public long? Beg2End { get; set; }

        /// <summary>
        /// <para>The second start time.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1725415474000</para>
        /// </summary>
        [NameInMap("beg2_start")]
        [Validation(Required=false)]
        public long? Beg2Start { get; set; }

        /// <summary>
        /// <para>The hot spot type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alloc</para>
        /// </summary>
        [NameInMap("hot_type")]
        [Validation(Required=false)]
        public string HotType { get; set; }

        /// <summary>
        /// <para>The first instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-2zei55fwj8nnu31h3z46&quot;</para>
        /// </summary>
        [NameInMap("instance1")]
        [Validation(Required=false)]
        public string Instance1 { get; set; }

        /// <summary>
        /// <para>The second instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("instance2")]
        [Validation(Required=false)]
        public string Instance2 { get; set; }

        /// <summary>
        /// <para>The process of the first instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("pid1")]
        [Validation(Required=false)]
        public long? Pid1 { get; set; }

        /// <summary>
        /// <para>The process of the second instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345</para>
        /// </summary>
        [NameInMap("pid2")]
        [Validation(Required=false)]
        public long? Pid2 { get; set; }

        /// <summary>
        /// <para>The name of the table to query.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>prof_on</para>
        /// </summary>
        [NameInMap("table")]
        [Validation(Required=false)]
        public string Table { get; set; }

    }

}
