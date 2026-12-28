// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class ReplaceDataPermissionUserGranularityRowsResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of authorization rows added in this overwrite operation compared to the original set.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("AddedCount")]
        [Validation(Required=false)]
        public int? AddedCount { get; set; }

        /// <summary>
        /// <para>The number of authorization rows for the user at this granularity after the overwrite operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("CurrentRowCount")]
        [Validation(Required=false)]
        public int? CurrentRowCount { get; set; }

        /// <summary>
        /// <para>The ID of the business system user corresponding to this overwrite operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>emp_001</para>
        /// </summary>
        [NameInMap("CustomerUserId")]
        [Validation(Required=false)]
        public string CustomerUserId { get; set; }

        /// <summary>
        /// <para>The unique identifier of the permission granularity corresponding to this overwrite operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dpgran_01j8example001</para>
        /// </summary>
        [NameInMap("GranularityId")]
        [Validation(Required=false)]
        public string GranularityId { get; set; }

        /// <summary>
        /// <para>The number of authorization rows for the user at this granularity before the overwrite operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PreviousRowCount")]
        [Validation(Required=false)]
        public int? PreviousRowCount { get; set; }

        /// <summary>
        /// <para>The number of authorization rows removed in this overwrite operation compared to the original set.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("RemovedCount")]
        [Validation(Required=false)]
        public int? RemovedCount { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. It is used to associate the request with server logs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0A1B2C3D-4E5F-6789-ABCD-EF0123456789</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. A value of true indicates success. If the request fails, an error response is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
