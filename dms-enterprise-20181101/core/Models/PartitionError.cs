// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class PartitionError : TeaModel {
        /// <summary>
        /// <para>Error Details.</para>
        /// 
        /// <b>Example:</b>
        /// <para>auth failed</para>
        /// </summary>
        [NameInMap("ErrorDetail")]
        [Validation(Required=false)]
        public string ErrorDetail { get; set; }

        /// <summary>
        /// <para>Partition values.</para>
        /// </summary>
        [NameInMap("Values")]
        [Validation(Required=false)]
        public List<string> Values { get; set; }

    }

}
