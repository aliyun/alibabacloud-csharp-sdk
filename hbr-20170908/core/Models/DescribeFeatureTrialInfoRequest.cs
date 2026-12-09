// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class DescribeFeatureTrialInfoRequest : TeaModel {
        /// <summary>
        /// <para>The feature type. Currently, only free trial information for Tablestore backup is supported.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OTS_BACKUP</para>
        /// </summary>
        [NameInMap("FeatureType")]
        [Validation(Required=false)]
        public string FeatureType { get; set; }

    }

}
