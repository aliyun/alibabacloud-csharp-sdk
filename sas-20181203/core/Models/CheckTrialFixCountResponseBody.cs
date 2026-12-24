// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class CheckTrialFixCountResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether the vulnerability can be fixed. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Supported.</description></item>
        /// <item><description><b>false</b>: Not supported.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("CanFix")]
        [Validation(Required=false)]
        public bool? CanFix { get; set; }

        /// <summary>
        /// <para>The number of fix operations to be consumed by this fix.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("ExpendCount")]
        [Validation(Required=false)]
        public int? ExpendCount { get; set; }

        /// <summary>
        /// <para>The number of remaining available fix operations after the current fix verification passes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("RemainCount")]
        [Validation(Required=false)]
        public int? RemainCount { get; set; }

        /// <summary>
        /// <para>The number of fixed vulnerabilities.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("RepairedCount")]
        [Validation(Required=false)]
        public int? RepairedCount { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>24A20733-10A0-4AF6-BE6B-E3322413BB68</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the edition is a trial edition. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Trial edition.</description></item>
        /// <item><description><b>false</b>: Non-trial edition.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("isTrial")]
        [Validation(Required=false)]
        public bool? IsTrial { get; set; }

    }

}
