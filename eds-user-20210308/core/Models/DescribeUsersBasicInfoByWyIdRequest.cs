// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eds_user20210308.Models
{
    public class DescribeUsersBasicInfoByWyIdRequest : TeaModel {
        /// <summary>
        /// <para>The Wuying business channel used for the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ENTERPRISE</para>
        /// </summary>
        [NameInMap("BusinessChannel")]
        [Validation(Required=false)]
        public string BusinessChannel { get; set; }

        /// <summary>
        /// <para>The list of Wuying account IDs to query.</para>
        /// </summary>
        [NameInMap("WyIds")]
        [Validation(Required=false)]
        public List<string> WyIds { get; set; }

    }

}
