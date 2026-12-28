// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class UpsertDataPermissionGranularityRowsResponseBody : TeaModel {
        /// <summary>
        /// <para>The unique identifier of the permission granularity corresponding to this write operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dpgran_01j8example001</para>
        /// </summary>
        [NameInMap("GranularityId")]
        [Validation(Required=false)]
        public string GranularityId { get; set; }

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
        /// <para>Indicates whether the request is successful. A value of true indicates a successful response. If the request fails, an error response is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of authorization data rows in the managed authorization table after this write operation is completed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>25</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

        /// <summary>
        /// <para>The number of authorization data rows that are successfully inserted or updated in this request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("UpsertedCount")]
        [Validation(Required=false)]
        public int? UpsertedCount { get; set; }

    }

}
