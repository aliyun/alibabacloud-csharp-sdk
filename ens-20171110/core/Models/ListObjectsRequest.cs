// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ens20171110.Models
{
    public class ListObjectsRequest : TeaModel {
        /// <summary>
        /// <para>The name of the bucket.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("BucketName")]
        [Validation(Required=false)]
        public string BucketName { get; set; }

        /// <summary>
        /// <para>The continuation token used for listing objects. If the maximum number of objects to return is reached and the listing is not complete, the response includes NextContinuationToken as the continuation token for the next listing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test1.txt</para>
        /// </summary>
        [NameInMap("ContinuationToken")]
        [Validation(Required=false)]
        public string ContinuationToken { get; set; }

        /// <summary>
        /// <para>The encoding type of object names in the response. Only URL encoding is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>url</para>
        /// </summary>
        [NameInMap("EncodingType")]
        [Validation(Required=false)]
        public string EncodingType { get; set; }

        /// <summary>
        /// <para>The starting point for listing objects. Objects are returned in alphabetical order starting from the marker. The marker is used to paginate results. The length of this parameter must be less than 1,024 bytes. If the marker does not exist in the list during a conditional query, the listing starts from the next object in alphabetical order after the marker.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a</para>
        /// </summary>
        [NameInMap("Marker")]
        [Validation(Required=false)]
        public string Marker { get; set; }

        /// <summary>
        /// <para>The maximum number of objects to list. Valid values: 0 to 1000. Default value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("MaxKeys")]
        [Validation(Required=false)]
        public long? MaxKeys { get; set; }

        /// <summary>
        /// <para>The prefix that returned objects must match. When you query objects by prefix, the returned object names still include the prefix. The length of this parameter must be less than 1,000 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b</para>
        /// </summary>
        [NameInMap("Prefix")]
        [Validation(Required=false)]
        public string Prefix { get; set; }

        /// <summary>
        /// <para>The starting point for listing objects. Objects are returned in alphabetical order starting from the specified start-after value. The start-after value is used to paginate results. The length of this parameter must be less than 1,000 bytes. If the start-after value does not exist in the list during a conditional query, the listing starts from the next object in alphabetical order after the start-after value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b</para>
        /// </summary>
        [NameInMap("StartAfter")]
        [Validation(Required=false)]
        public string StartAfter { get; set; }

    }

}
