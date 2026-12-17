// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyHybridPaidModuleSwitchRequest : TeaModel {
        /// <summary>
        /// <para>The switch for the hybrid billing feature. Valid values:</para>
        /// <para><b>0</b>: Disabled.</para>
        /// <para><b>1</b>: Enabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("HybridSwitch")]
        [Validation(Required=false)]
        public int? HybridSwitch { get; set; }

        /// <summary>
        /// <para>The hybrid billing instance ID.</para>
        /// <remarks>
        /// <para>You can invoke the DescribeVersionConfig operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>sas-b5***</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

    }

}
