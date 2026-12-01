// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SasRasp20240727.Models
{
    public class DescribeSaeMsgByPodListRequest : TeaModel {
        /// <summary>
        /// <para>The message language. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>zh: Chinese.</description></item>
        /// <item><description>en: English.</description></item>
        /// </list>
        /// <para>Default value: zh.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The list of pod UIDs of the SAE instances to query. You can specify up to 50 pod UIDs.</para>
        /// </summary>
        [NameInMap("PodIdList")]
        [Validation(Required=false)]
        public List<string> PodIdList { get; set; }

    }

}
