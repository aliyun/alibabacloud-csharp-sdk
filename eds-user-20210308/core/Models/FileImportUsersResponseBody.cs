// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eds_user20210308.Models
{
    public class FileImportUsersResponseBody : TeaModel {
        /// <summary>
        /// <para>The batch number of the current user import.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000123456789012</para>
        /// </summary>
        [NameInMap("BatchNo")]
        [Validation(Required=false)]
        public long? BatchNo { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1CBAFFAB-B697-4049-A9B1-67E1FC5F****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
